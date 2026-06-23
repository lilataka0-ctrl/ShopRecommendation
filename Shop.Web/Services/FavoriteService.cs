using Microsoft.EntityFrameworkCore;
using Shop.Data;
using Shop.Data.Models;

namespace Shop.Web.Services
{
    public class FavoriteService
    {
        private readonly ApplicationDbContext _context;

        public FavoriteService(ApplicationDbContext context)
        {
            _context = context;
        }

        // Получить список избранных товаров пользователя
        public async Task<List<Product>> GetUserFavoritesAsync(int userId)
        {
            var favorites = await _context.Favorites
                .Include(f => f.Product)
                .Where(f => f.UserId == userId)
                .Select(f => f.Product!)
                .ToListAsync();

            return favorites;
        }

        // Проверить, находится ли товар в избранном
        public async Task<bool> IsFavoriteAsync(int userId, int productId)
        {
            return await _context.Favorites
                .AnyAsync(f => f.UserId == userId && f.ProductId == productId);
        }

        // Добавить товар в избранное
        public async Task AddFavoriteAsync(int userId, int productId)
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
                await _context.SaveChangesAsync();
            }
        }

        // Удалить товар из избранного
        public async Task RemoveFavoriteAsync(int userId, int productId)
        {
            var favorite = await _context.Favorites
                .FirstOrDefaultAsync(f => f.UserId == userId && f.ProductId == productId);

            if (favorite != null)
            {
                _context.Favorites.Remove(favorite);
                await _context.SaveChangesAsync();
            }
        }

        // Переключить статус избранного (добавить/удалить)
        public async Task<bool> ToggleFavoriteAsync(int userId, int productId)
        {
            if (await IsFavoriteAsync(userId, productId))
            {
                await RemoveFavoriteAsync(userId, productId);
                return false; // Удалено из избранного
            }
            else
            {
                await AddFavoriteAsync(userId, productId);
                return true; // Добавлено в избранное
            }
        }

        // Получить количество избранных товаров
        public async Task<int> GetFavoritesCountAsync(int userId)
        {
            return await _context.Favorites
                .CountAsync(f => f.UserId == userId);
        }
    }
}