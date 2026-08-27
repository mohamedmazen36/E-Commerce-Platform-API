using ECommercePlatform.DataAccess.Context;
using ECommercePlatform.DataAccess.Entities;
using ECommercePlatform.DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommercePlatform.DataAccess.Repositories.Implementations
{
    public class WishlistItemRepository : IWishlistItemRepository
    {
        private readonly ECommercePlatformDbContext _context;

        public WishlistItemRepository(ECommercePlatformDbContext context)
        {
            _context = context;
        }

        public async Task<List<WishlistItem>> GetAllAsync()
        {
            return await _context.WishlistItems
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<List<WishlistItem>> GetByWishlistIdAsync(long wishlistId)
        {
            return await _context.WishlistItems
                .Where(wi => wi.WishlistId == wishlistId)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<WishlistItem?> GetByIdAsync(long wishlistItemId)
        {
            return await _context.WishlistItems.FindAsync(wishlistItemId);
        }

        public async Task AddAsync(WishlistItem wishlistItem)
        {
            await _context.WishlistItems.AddAsync(wishlistItem);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(WishlistItem wishlistItem)
        {
            _context.WishlistItems.Remove(wishlistItem);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> ExistsByWishlistAndProductAsync(long wishlistId, long productId)
        {
            return await _context.WishlistItems
                .AnyAsync(wi => wi.WishlistId == wishlistId && wi.ProductId == productId);
        }
    }
}