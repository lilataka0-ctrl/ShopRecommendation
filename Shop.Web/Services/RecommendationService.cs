using Microsoft.EntityFrameworkCore;
using Microsoft.ML;
using Microsoft.ML.Trainers;
using Shop.Data;
using Shop.Data.Models;
using Shop.Core.ML;

namespace Shop.Web.Services
{
    public class RecommendationService : IDisposable
    {
        private readonly ApplicationDbContext _context;
        private readonly MLContext _mlContext;
        private ITransformer? _model;
        private bool _isInitialized = false;
        private readonly object _lock = new object();

        public RecommendationService(ApplicationDbContext context)
        {
            _context = context;
            _mlContext = new MLContext(seed: 42);
        }

        public async Task TrainMatrixFactorizationModelAsync()
        {
            await Task.Run(() =>
            {
                lock (_lock)
                {
                    try
                    {
                        var ratings = _context.Ratings
                            .Select(r => new RatingData
                            {
                                UserId = (uint)r.UserId,
                                ProductId = (uint)r.ProductId,
                                Rating = (float)r.Score
                            })
                            .ToList();

                        if (!ratings.Any())
                        {
                            _isInitialized = false;
                            return;
                        }

                        var dataView = _mlContext.Data.LoadFromEnumerable(ratings);

                        var pipeline = _mlContext.Transforms.Conversion.MapValueToKey(
                                inputColumnName: nameof(RatingData.UserId),
                                outputColumnName: nameof(RatingData.UserId))
                            .Append(_mlContext.Transforms.Conversion.MapValueToKey(
                                inputColumnName: nameof(RatingData.ProductId),
                                outputColumnName: nameof(RatingData.ProductId)))
                            .Append(_mlContext.Recommendation().Trainers.MatrixFactorization(
                                labelColumnName: nameof(RatingData.Rating),
                                matrixColumnIndexColumnName: nameof(RatingData.UserId),
                                matrixRowIndexColumnName: nameof(RatingData.ProductId),
                                approximationRank: 20,
                                learningRate: 0.1,
                                numberOfIterations: 30));

                        _model = pipeline.Fit(dataView);
                        _isInitialized = true;
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Ошибка обучения модели: {ex.Message}");
                        _isInitialized = false;
                    }
                }
            });
        }

        public async Task<List<string>> GetUserPreferredCategoriesAsync(int userId)
        {
            var categories = new List<string>();

            // 1. Из поисковых запросов
            var searchCategories = await _context.SearchQueries
                .Where(s => s.UserId == userId && s.DetectedCategory != null)
                .GroupBy(s => s.DetectedCategory!)
                .OrderByDescending(g => g.Count())
                .Select(g => g.Key)
                .Take(5)
                .ToListAsync();
            categories.AddRange(searchCategories);

            // 2. Из избранного
            var favoriteCategories = await _context.Favorites
                .Where(f => f.UserId == userId)
                .Join(_context.Products, f => f.ProductId, p => p.Id, (f, p) => p.Category)
                .GroupBy(c => c)
                .OrderByDescending(g => g.Count())
                .Select(g => g.Key)
                .Take(5)
                .ToListAsync();
            categories.AddRange(favoriteCategories);

            // 3. Из корзины
            var cartCategories = await _context.Carts
                .Where(c => c.UserId == userId)
                .SelectMany(c => c.CartItems)
                .Join(_context.Products, ci => ci.ProductId, p => p.Id, (ci, p) => p.Category)
                .GroupBy(c => c)
                .OrderByDescending(g => g.Count())
                .Select(g => g.Key)
                .Take(3)
                .ToListAsync();
            categories.AddRange(cartCategories);

            return categories.Distinct().ToList();
        }

        public async Task<List<Product>> GetSmartRecommendationsAsync(int userId, int count = 10)
        {
            try
            {
                var allProducts = await _context.Products.ToListAsync();

                var favoriteIds = (await _context.Favorites
                    .Where(f => f.UserId == userId)
                    .Select(f => f.ProductId)
                    .ToListAsync()).ToHashSet();

                var cartIds = (await _context.Carts
                    .Where(c => c.UserId == userId)
                    .SelectMany(c => c.CartItems)
                    .Select(ci => ci.ProductId)
                    .ToListAsync()).ToHashSet();

                var userRatings = await _context.Ratings
                    .Where(r => r.UserId == userId)
                    .ToDictionaryAsync(r => r.ProductId, r => r.Score);

                var recentSearches = await _context.SearchQueries
                    .Where(s => s.UserId == userId)
                    .OrderByDescending(s => s.SearchedAt)
                    .Take(10)
                    .Select(s => s.QueryText)
                    .ToListAsync();

                var preferredCategories = await GetUserPreferredCategoriesAsync(userId);

                var scoredProducts = new List<Tuple<Product, float>>();

                bool useML = _isInitialized && _model != null;
                var predictionEngine = useML
                    ? _mlContext.Model.CreatePredictionEngine<RatingData, RatingPrediction>(_model)
                    : null;

                foreach (var product in allProducts)
                {
                    float score = 0;
                    float matchCount = 0;

                    // 1. Совпадение с поисковыми запросами (ВЕС 0.3)
                    if (recentSearches.Any())
                    {
                        foreach (var query in recentSearches)
                        {
                            if (!string.IsNullOrEmpty(query))
                            {
                                var lowerQuery = query.ToLower();
                                if (product.Name.ToLower().Contains(lowerQuery) ||
                                    product.Description.ToLower().Contains(lowerQuery) ||
                                    product.Category.ToLower().Contains(lowerQuery))
                                {
                                    score += 0.3f;
                                    matchCount++;
                                    break;
                                }
                            }
                        }
                    }

                    // 2. Совпадение с предпочтительными категориями (ВЕС 0.25)
                    if (preferredCategories.Contains(product.Category))
                    {
                        score += 0.25f;
                    }

                    // 3. Реальная оценка пользователя (ВЕС 0.2)
                    if (userRatings.TryGetValue(product.Id, out int userRating))
                    {
                        score += (userRating / 5.0f) * 0.2f;
                    }

                    // 4. В избранном (ВЕС 0.15)
                    if (favoriteIds.Contains(product.Id))
                    {
                        score += 0.15f;
                    }

                    // 5. В корзине (ВЕС 0.1)
                    if (cartIds.Contains(product.Id))
                    {
                        score += 0.1f;
                    }

                    // 6. Общий рейтинг товара (ВЕС 0.05)
                    float ratingScore = (float)(product.AverageRating / 5.0);
                    score += ratingScore * 0.05f;

                    // 7. ML-предсказание (ВЕС 0.05)
                    if (predictionEngine != null)
                    {
                        try
                        {
                            var ratingData = new RatingData
                            {
                                UserId = (uint)userId,
                                ProductId = (uint)product.Id
                            };
                            var prediction = predictionEngine.Predict(ratingData);
                            var mlScore = Math.Max(0, Math.Min(5, prediction.Score));
                            score += mlScore / 5.0f * 0.05f;
                        }
                        catch { }
                    }

                    if (matchCount >= 2)
                    {
                        score += 0.1f;
                    }

                    if (score > 0)
                    {
                        scoredProducts.Add(new Tuple<Product, float>(product, score));
                    }
                }

                var filtered = scoredProducts
                    .Where(p => !favoriteIds.Contains(p.Item1.Id) && !cartIds.Contains(p.Item1.Id))
                    .OrderByDescending(p => p.Item2)
                    .Take(count)
                    .ToList();

                if (filtered.Count < count && preferredCategories.Any())
                {
                    var extraFromCategories = allProducts
                        .Where(p => preferredCategories.Contains(p.Category) &&
                                   !favoriteIds.Contains(p.Id) &&
                                   !cartIds.Contains(p.Id) &&
                                   !filtered.Any(r => r.Item1.Id == p.Id))
                        .OrderByDescending(p => p.AverageRating)
                        .Take(count - filtered.Count)
                        .Select(p => new Tuple<Product, float>(p, 0.02f))
                        .ToList();

                    filtered.AddRange(extraFromCategories);
                }

                if (filtered.Count < count)
                {
                    var popular = await GetPopularProductsAsync(count - filtered.Count + 2);
                    foreach (var p in popular)
                    {
                        if (!filtered.Any(r => r.Item1.Id == p.Id) &&
                            !favoriteIds.Contains(p.Id) &&
                            !cartIds.Contains(p.Id))
                        {
                            filtered.Add(new Tuple<Product, float>(p, 0.01f));
                        }
                    }
                }

                return filtered
                    .OrderByDescending(p => p.Item2)
                    .Take(count)
                    .Select(p => p.Item1)
                    .ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в рекомендациях: {ex.Message}");
                return await GetPopularProductsAsync(count);
            }
        }

        public async Task<List<Product>> GetSimilarProductsAsync(int productId, int count = 4)
        {
            var product = await _context.Products
                .FirstOrDefaultAsync(p => p.Id == productId);

            if (product == null)
                return new List<Product>();

            var similar = await _context.Products
                .Where(p => p.Category == product.Category && p.Id != productId)
                .OrderByDescending(p => p.AverageRating)
                .Take(count)
                .ToListAsync();

            if (similar.Count < count)
            {
                var extra = await _context.Products
                    .Where(p => p.Id != productId && !similar.Contains(p))
                    .OrderByDescending(p => p.PurchaseCount)
                    .Take(count - similar.Count)
                    .ToListAsync();
                similar.AddRange(extra);
            }

            return similar;
        }

        public async Task<List<Product>> GetPopularProductsAsync(int count = 6)
        {
            return await _context.Products
                .OrderByDescending(p => p.PurchaseCount)
                .ThenByDescending(p => p.AverageRating)
                .Take(count)
                .ToListAsync();
        }

        public async Task<List<Product>> GetCompanionProductsAsync(int userId, int count = 4)
        {
            try
            {
                var cartCategories = await _context.Carts
                    .Where(c => c.UserId == userId)
                    .SelectMany(c => c.CartItems)
                    .Join(_context.Products, ci => ci.ProductId, p => p.Id, (ci, p) => p.Category)
                    .Distinct()
                    .ToListAsync();

                if (!cartCategories.Any())
                    return await GetPopularProductsAsync(count);

                var companions = await _context.Products
                    .Where(p => cartCategories.Contains(p.Category))
                    .OrderByDescending(p => p.PurchaseCount)
                    .ThenByDescending(p => p.AverageRating)
                    .Take(count * 2)
                    .ToListAsync();

                var cartProductIds = (await _context.Carts
                    .Where(c => c.UserId == userId)
                    .SelectMany(c => c.CartItems)
                    .Select(ci => ci.ProductId)
                    .ToListAsync()).ToHashSet();

                companions = companions
                    .Where(p => !cartProductIds.Contains(p.Id))
                    .Take(count)
                    .ToList();

                if (companions.Count < count)
                {
                    var extra = await GetPopularProductsAsync(count - companions.Count);
                    companions.AddRange(extra.Where(p => !companions.Contains(p)));
                }

                return companions;
            }
            catch
            {
                return await GetPopularProductsAsync(count);
            }
        }

        public void Dispose()
        {
            // Освобождение ресурсов
        }
    }
}