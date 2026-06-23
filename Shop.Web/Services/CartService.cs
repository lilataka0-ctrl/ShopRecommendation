using Microsoft.EntityFrameworkCore;
using Shop.Data;
using Shop.Data.Models;

namespace Shop.Web.Services
{
    public class CartService
    {
        private readonly ApplicationDbContext _context;

        public CartService(ApplicationDbContext context)
        {
            _context = context;
        }

        // Получить корзину пользователя (или создать новую)
        public async Task<Cart> GetCartByUserIdAsync(int userId)
        {
            var cart = await _context.Carts
                .Include(c => c.CartItems)
                    .ThenInclude(ci => ci.Product)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null)
            {
                cart = new Cart { UserId = userId };
                _context.Carts.Add(cart);
                await _context.SaveChangesAsync();
            }

            return cart;
        }

        // Добавить товар в корзину
        public async Task AddToCartAsync(int userId, int productId, int quantity = 1)
        {
            var cart = await GetCartByUserIdAsync(userId);

            var existingItem = cart.CartItems.FirstOrDefault(ci => ci.ProductId == productId);

            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
            }
            else
            {
                var cartItem = new CartItem
                {
                    CartId = cart.Id,
                    ProductId = productId,
                    Quantity = quantity
                };
                _context.CartItems.Add(cartItem);
            }

            await _context.SaveChangesAsync();
        }

        // Удалить товар из корзины
        public async Task RemoveFromCartAsync(int userId, int productId)
        {
            var cart = await GetCartByUserIdAsync(userId);
            var item = cart.CartItems.FirstOrDefault(ci => ci.ProductId == productId);

            if (item != null)
            {
                _context.CartItems.Remove(item);
                await _context.SaveChangesAsync();
            }
        }

        // Очистить корзину (ОДИН РАЗ!)
        public async Task ClearCartAsync(int userId)
        {
            var cart = await GetCartByUserIdAsync(userId);
            _context.CartItems.RemoveRange(cart.CartItems);
            await _context.SaveChangesAsync();
        }

        // Получить общее количество товаров в корзине
        public async Task<int> GetCartItemsCountAsync(int userId)
        {
            var cart = await GetCartByUserIdAsync(userId);
            return cart.CartItems.Sum(ci => ci.Quantity);
        }

        // Получить общую стоимость корзины
        public async Task<decimal> GetCartTotalAsync(int userId)
        {
            var cart = await GetCartByUserIdAsync(userId);
            return cart.CartItems.Sum(ci => ci.Product!.Price * ci.Quantity);
        }
    }
}