using Microsoft.EntityFrameworkCore;
using Shop.Data;
using Shop.Data.Models;

namespace Shop.Web.Services
{
    public class TrackingService
    {
        private readonly ApplicationDbContext _context;

        public TrackingService(ApplicationDbContext context)
        {
            _context = context;
        }

        // ============================================================
        // ЛОГИРОВАНИЕ ПРОСМОТРА ТОВАРА
        // ============================================================
        public async Task LogViewAsync(int userId, int productId)
        {
            await Task.CompletedTask;
        }

        // ============================================================
        // ЛОГИРОВАНИЕ ПОИСКОВОГО ЗАПРОСА
        // ============================================================
        public async Task LogSearchAsync(int userId, string query, string? detectedCategory = null)
        {
            var searchQuery = new SearchQuery
            {
                UserId = userId,
                QueryText = query,
                DetectedCategory = detectedCategory,
                SearchedAt = DateTime.Now
            };

            _context.SearchQueries.Add(searchQuery);
            await _context.SaveChangesAsync();
        }

        // ============================================================
        // ДОБАВЛЕНИЕ/ОБНОВЛЕНИЕ ОЦЕНКИ
        // ============================================================
        private async Task AddOrUpdateRatingAsync(int userId, int productId, int score)
        {
            var existingRating = await _context.Ratings
                .FirstOrDefaultAsync(r => r.UserId == userId && r.ProductId == productId);

            if (existingRating != null)
            {
                existingRating.Score = score;
                existingRating.CreatedAt = DateTime.Now;
            }
            else
            {
                var rating = new Rating
                {
                    UserId = userId,
                    ProductId = productId,
                    Score = score,
                    CreatedAt = DateTime.Now
                };
                _context.Ratings.Add(rating);
            }
        }

        // ============================================================
        // ЛОГИРОВАНИЕ ДОБАВЛЕНИЯ В КОРЗИНУ
        // ============================================================
        public async Task LogAddToCartAsync(int userId, int productId)
        {
            await AddOrUpdateRatingAsync(userId, productId, 4);
            await _context.SaveChangesAsync();
        }

        // ============================================================
        // ЛОГИРОВАНИЕ ОЦЕНКИ
        // ============================================================
        public async Task LogRatingAsync(int userId, int productId, int score)
        {
            await AddOrUpdateRatingAsync(userId, productId, score);
            await _context.SaveChangesAsync();
        }

        // ============================================================
        // ЛОГИРОВАНИЕ ДОБАВЛЕНИЯ В ИЗБРАННОЕ
        // ============================================================
        public async Task LogFavoriteAsync(int userId, int productId)
        {
            var existing = await _context.Favorites
                .FirstOrDefaultAsync(f => f.UserId == userId && f.ProductId == productId);

            if (existing == null)
            {
                var favorite = new Favorite
                {
                    UserId = userId,
                    ProductId = productId,
                    AddedAt = DateTime.Now
                };
                _context.Favorites.Add(favorite);

                await AddOrUpdateRatingAsync(userId, productId, 5);
                await _context.SaveChangesAsync();
            }
        }

        // ============================================================
        // ЛОГИРОВАНИЕ УДАЛЕНИЯ ИЗ ИЗБРАННОГО
        // ============================================================
        public async Task LogUnfavoriteAsync(int userId, int productId)
        {
            var favorite = await _context.Favorites
                .FirstOrDefaultAsync(f => f.UserId == userId && f.ProductId == productId);

            if (favorite != null)
            {
                _context.Favorites.Remove(favorite);

                var rating = await _context.Ratings
                    .FirstOrDefaultAsync(r => r.UserId == userId && r.ProductId == productId);
                if (rating != null)
                {
                    rating.Score = 1;
                    await _context.SaveChangesAsync();
                }
                await _context.SaveChangesAsync();
            }
        }

        // ============================================================
        // ЛОГИРОВАНИЕ ПОКУПКИ
        // ============================================================
        public async Task LogPurchaseAsync(int userId, int orderId)
        {
            await Task.CompletedTask;
        }
    }
}