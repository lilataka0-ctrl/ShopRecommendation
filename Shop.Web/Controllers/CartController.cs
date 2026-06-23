using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shop.Data;
using Shop.Data.Models;
using Shop.Web.Services;
using System.Security.Claims;

namespace Shop.Web.Controllers
{
    [Authorize]
    public class CartController : Controller
    {
        private readonly CartService _cartService;
        private readonly ApplicationDbContext _context;
        private readonly IServiceProvider _serviceProvider;

        public CartController(CartService cartService, ApplicationDbContext context, IServiceProvider serviceProvider)
        {
            _cartService = cartService;
            _context = context;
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
        // ОТОБРАЖЕНИЕ КОРЗИНЫ
        // ============================================================
        public async Task<IActionResult> Index()
        {
            try
            {
                var userId = GetUserId();
                var cart = await _cartService.GetCartByUserIdAsync(userId);
                var total = await _cartService.GetCartTotalAsync(userId);
                ViewBag.Total = total;
                return View(cart);
            }
            catch
            {
                return View(new Cart());
            }
        }

        // ============================================================
        // ДОБАВЛЕНИЕ В КОРЗИНУ (ОБЫЧНЫЙ POST)
        // ============================================================
        [HttpPost]
        public async Task<IActionResult> AddToCart(int productId, int quantity = 1)
        {
            try
            {
                var userId = GetUserId();
                await _cartService.AddToCartAsync(userId, productId, quantity);

                var trackingService = _serviceProvider.GetService<TrackingService>();
                if (trackingService != null)
                {
                    await trackingService.LogAddToCartAsync(userId, productId);
                }

                TempData["Success"] = "Товар добавлен в корзину";
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }
            return RedirectToAction("Index", "Products");
        }

        // ============================================================
        // AJAX: ДОБАВЛЕНИЕ В КОРЗИНУ (ВОЗВРАЩАЕТ JSON)
        // ============================================================
        [HttpPost]
        public async Task<IActionResult> AddToCartAjax(int productId, int quantity = 1)
        {
            try
            {
                var userId = GetUserId();
                await _cartService.AddToCartAsync(userId, productId, quantity);

                var trackingService = _serviceProvider.GetService<TrackingService>();
                if (trackingService != null)
                {
                    await trackingService.LogAddToCartAsync(userId, productId);
                }

                var count = await _cartService.GetCartItemsCountAsync(userId);
                var total = await _cartService.GetCartTotalAsync(userId);

                return Json(new
                {
                    success = true,
                    message = "Товар добавлен в корзину",
                    cartCount = count,
                    total = total.ToString("C")
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // ============================================================
        // УДАЛЕНИЕ ИЗ КОРЗИНЫ (ОБЫЧНЫЙ POST)
        // ============================================================
        [HttpPost]
        public async Task<IActionResult> RemoveFromCart(int productId)
        {
            try
            {
                var userId = GetUserId();
                await _cartService.RemoveFromCartAsync(userId, productId);
                TempData["Success"] = "Товар удалён из корзины";
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }
            return RedirectToAction("Index");
        }

        // ============================================================
        // AJAX: УДАЛЕНИЕ ИЗ КОРЗИНЫ (ВОЗВРАЩАЕТ JSON)
        // ============================================================
        [HttpPost]
        public async Task<IActionResult> RemoveFromCartAjax(int productId)
        {
            try
            {
                var userId = GetUserId();
                await _cartService.RemoveFromCartAsync(userId, productId);
                var count = await _cartService.GetCartItemsCountAsync(userId);
                var total = await _cartService.GetCartTotalAsync(userId);

                return Json(new
                {
                    success = true,
                    message = "Товар удалён из корзины",
                    cartCount = count,
                    total = total.ToString("C")
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // ============================================================
        // ОЧИСТКА КОРЗИНЫ
        // ============================================================
        [HttpPost]
        public async Task<IActionResult> ClearCart()
        {
            try
            {
                var userId = GetUserId();
                await _cartService.ClearCartAsync(userId);
                TempData["Success"] = "Корзина очищена";
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }
            return RedirectToAction("Index");
        }

        // ============================================================
        // ОБНОВЛЕНИЕ КОЛИЧЕСТВА
        // ============================================================
        [HttpPost]
        public async Task<IActionResult> UpdateQuantity(int productId, int quantity)
        {
            try
            {
                var userId = GetUserId();
                var cart = await _cartService.GetCartByUserIdAsync(userId);
                var item = cart.CartItems.FirstOrDefault(ci => ci.ProductId == productId);

                if (item != null)
                {
                    if (quantity <= 0)
                    {
                        _context.CartItems.Remove(item);
                        TempData["Success"] = "Товар удалён из корзины";
                    }
                    else
                    {
                        item.Quantity = quantity;
                        TempData["Success"] = "Количество обновлено";
                    }
                    await _context.SaveChangesAsync();
                }
                else
                {
                    TempData["Error"] = "Товар не найден в корзине";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }
            return RedirectToAction("Index");
        }
    }
}