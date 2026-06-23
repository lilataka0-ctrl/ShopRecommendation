using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shop.Data.Models;
using Shop.Web.Services;
using System.Security.Claims;

namespace Shop.Web.Controllers
{
    [Authorize]
    public class FavoritesController : Controller
    {
        private readonly FavoriteService _favoriteService;
        private readonly IServiceProvider _serviceProvider;

        public FavoritesController(FavoriteService favoriteService, IServiceProvider serviceProvider)
        {
            _favoriteService = favoriteService;
            _serviceProvider = serviceProvider;
        }

        private int GetUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim))
            {
                throw new Exception("Пользователь не авторизован");
            }
            return int.Parse(userIdClaim);
        }

        // ============================================================
        // ОТОБРАЖЕНИЕ ИЗБРАННОГО
        // ============================================================
        public async Task<IActionResult> Index()
        {
            try
            {
                var userId = GetUserId();
                var favorites = await _favoriteService.GetUserFavoritesAsync(userId);
                return View(favorites);
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                return View(new List<Product>());
            }
        }

        // ============================================================
        // ДОБАВЛЕНИЕ В ИЗБРАННОЕ (ОБЫЧНЫЙ POST)
        // ============================================================
        [HttpPost]
        public async Task<IActionResult> Add(int productId)
        {
            try
            {
                var userId = GetUserId();
                await _favoriteService.AddFavoriteAsync(userId, productId);

                var trackingService = _serviceProvider.GetService<TrackingService>();
                if (trackingService != null)
                {
                    await trackingService.LogFavoriteAsync(userId, productId);
                }

                TempData["Success"] = "Добавлено в избранное";
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }
            return RedirectToAction("Index", "Products");
        }

        // ============================================================
        // УДАЛЕНИЕ ИЗ ИЗБРАННОГО (ОБЫЧНЫЙ POST)
        // ============================================================
        [HttpPost]
        public async Task<IActionResult> Remove(int productId)
        {
            try
            {
                var userId = GetUserId();
                await _favoriteService.RemoveFavoriteAsync(userId, productId);

                var trackingService = _serviceProvider.GetService<TrackingService>();
                if (trackingService != null)
                {
                    await trackingService.LogUnfavoriteAsync(userId, productId);
                }

                TempData["Success"] = "Удалено из избранного";
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }
            return RedirectToAction("Index");
        }

        // ============================================================
        // ПЕРЕКЛЮЧЕНИЕ ИЗБРАННОГО (ОБЫЧНЫЙ POST)
        // ============================================================
        [HttpPost]
        public async Task<IActionResult> Toggle(int productId)
        {
            try
            {
                var userId = GetUserId();
                var isFavorite = await _favoriteService.ToggleFavoriteAsync(userId, productId);

                var trackingService = _serviceProvider.GetService<TrackingService>();
                if (trackingService != null)
                {
                    if (isFavorite)
                        await trackingService.LogFavoriteAsync(userId, productId);
                    else
                        await trackingService.LogUnfavoriteAsync(userId, productId);
                }

                TempData["Success"] = isFavorite ? "Добавлено в избранное" : "Удалено из избранного";
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }
            return RedirectToAction("Index", "Products");
        }

        // ============================================================
        // AJAX: ПЕРЕКЛЮЧЕНИЕ ИЗБРАННОГО (ВОЗВРАЩАЕТ JSON)
        // ============================================================
        [HttpPost]
        public async Task<IActionResult> ToggleAjax(int productId)
        {
            try
            {
                var userId = GetUserId();
                var isFavorite = await _favoriteService.ToggleFavoriteAsync(userId, productId);

                var trackingService = _serviceProvider.GetService<TrackingService>();
                if (trackingService != null)
                {
                    if (isFavorite)
                        await trackingService.LogFavoriteAsync(userId, productId);
                    else
                        await trackingService.LogUnfavoriteAsync(userId, productId);
                }

                var count = await _favoriteService.GetFavoritesCountAsync(userId);

                return Json(new
                {
                    success = true,
                    message = isFavorite ? "Добавлено в избранное" : "Удалено из избранного",
                    isFavorite = isFavorite,
                    favoritesCount = count
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // ============================================================
        // AJAX: ПРОВЕРКА СТАТУСА ИЗБРАННОГО
        // ============================================================
        [HttpGet]
        public async Task<IActionResult> IsFavorite(int productId)
        {
            try
            {
                var userId = GetUserId();
                var isFavorite = await _favoriteService.IsFavoriteAsync(userId, productId);
                return Json(new { isFavorite });
            }
            catch
            {
                return Json(new { isFavorite = false });
            }
        }
    }
}