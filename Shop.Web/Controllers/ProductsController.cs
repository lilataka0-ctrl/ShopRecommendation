using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shop.Data;
using Shop.Data.Models;
using Shop.Web.Services;
using System.Security.Claims;

namespace Shop.Web.Controllers
{
    public class ProductsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly RecommendationService _recommendationService;
        private readonly TrackingService _trackingService;

        public ProductsController(
            ApplicationDbContext context,
            RecommendationService recommendationService,
            TrackingService trackingService)
        {
            _context = context;
            _recommendationService = recommendationService;
            _trackingService = trackingService;
        }

        public async Task<IActionResult> Index()
        {
            var products = await _context.Products.ToListAsync();
            return View(products);
        }

        public async Task<IActionResult> Search(string query, string category = "")
        {
            int userId = 0;
            if (User.Identity?.IsAuthenticated == true)
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (!string.IsNullOrEmpty(userIdClaim))
                {
                    userId = int.Parse(userIdClaim);
                }
            }

            var productsQuery = _context.Products.AsQueryable();

            if (!string.IsNullOrEmpty(category))
            {
                productsQuery = productsQuery.Where(p => p.Category == category);
            }

            if (!string.IsNullOrWhiteSpace(query))
            {
                productsQuery = productsQuery.Where(p =>
                    p.Name.Contains(query) ||
                    p.Description.Contains(query) ||
                    p.Category.Contains(query));
            }
            else
            {
                var popular = await _recommendationService.GetPopularProductsAsync(20);
                ViewBag.Query = query;
                ViewBag.Category = category;
                ViewBag.IsSearch = false;
                return View(popular);
            }

            if (userId > 0 && !string.IsNullOrWhiteSpace(query))
            {
                string? detectedCategory = DetectCategoryFromQuery(query);
                await _trackingService.LogSearchAsync(userId, query, detectedCategory);
            }

            var products = await productsQuery.ToListAsync();

            if (userId > 0 && products.Any())
            {
                var favorites = await _context.Favorites
                    .Where(f => f.UserId == userId)
                    .Select(f => f.ProductId)
                    .ToListAsync();

                var ratings = await _context.Ratings
                    .Where(r => r.UserId == userId)
                    .ToDictionaryAsync(r => r.ProductId, r => r.Score);

                var rankedProducts = products.Select(p => new
                {
                    Product = p,
                    Score = CalculateProductScore(p, favorites, ratings, query)
                })
                .OrderByDescending(x => x.Score)
                .Select(x => x.Product)
                .ToList();

                ViewBag.Query = query;
                ViewBag.Category = category;
                ViewBag.IsSearch = true;
                ViewBag.ResultCount = rankedProducts.Count;
                return View(rankedProducts);
            }

            var sortedProducts = products
                .OrderByDescending(p => p.PurchaseCount)
                .ThenByDescending(p => p.AverageRating)
                .ToList();

            ViewBag.Query = query;
            ViewBag.Category = category;
            ViewBag.IsSearch = true;
            ViewBag.ResultCount = sortedProducts.Count;
            return View(sortedProducts);
        }

        private string? DetectCategoryFromQuery(string query)
        {
            var categories = _context.Products
                .Select(p => p.Category)
                .Distinct()
                .ToList();

            var lowerQuery = query.ToLower();

            foreach (var category in categories)
            {
                if (lowerQuery.Contains(category.ToLower()))
                    return category;
            }

            var keywords = new Dictionary<string, string>
            {
                { "телефон", "Смартфоны" },
                { "смартфон", "Смартфоны" },
                { "iphone", "Смартфоны" },
                { "samsung", "Смартфоны" },
                { "ноутбук", "Ноутбуки" },
                { "планшет", "Планшеты" },
                { "наушник", "Аудио" },
                { "колонк", "Аудио" },
                { "монитор", "Мониторы" },
                { "клавиатур", "Компьютерные аксессуары" },
                { "мышь", "Компьютерные аксессуары" },
                { "книг", "Книги" },
                { "игр", "Игры" },
                { "робот", "Домашняя техника" },
                { "пылесос", "Домашняя техника" },
                { "роутер", "Сетевое оборудование" },
                { "ssd", "Хранение данных" },
                { "флешк", "Хранение данных" }
            };

            foreach (var kvp in keywords)
            {
                if (lowerQuery.Contains(kvp.Key))
                    return kvp.Value;
            }

            return null;
        }

        private float CalculateProductScore(Product product, List<int> favorites, Dictionary<int, int> ratings, string query)
        {
            float score = 0;

            float textScore = 0;
            if (!string.IsNullOrWhiteSpace(query))
            {
                var lowerQuery = query.ToLower();
                var lowerName = product.Name.ToLower();
                var lowerDesc = product.Description.ToLower();

                if (lowerName.Contains(lowerQuery))
                    textScore += 0.8f;
                if (lowerDesc.Contains(lowerQuery))
                    textScore += 0.5f;
                if (lowerName.StartsWith(lowerQuery))
                    textScore += 1.0f;
                if (lowerName.Split(' ').Any(w => w.StartsWith(lowerQuery)))
                    textScore += 0.6f;
            }
            score += textScore * 0.4f;

            if (favorites.Contains(product.Id))
                score += 0.3f;

            if (ratings.TryGetValue(product.Id, out int userRating))
            {
                score += (userRating / 5.0f) * 0.2f;
            }

            float popularityScore = Math.Min(1.0f, product.PurchaseCount / 100.0f);
            score += popularityScore * 0.1f;

            return score;
        }

        public async Task<IActionResult> Details(int id)
        {
            var product = await _context.Products
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
                return NotFound();

            return View(product);
        }

        public async Task<IActionResult> GetCategories()
        {
            var categories = await _context.Products
                .Select(p => p.Category)
                .Distinct()
                .OrderBy(c => c)
                .ToListAsync();

            return Json(categories);
        }
    }
}