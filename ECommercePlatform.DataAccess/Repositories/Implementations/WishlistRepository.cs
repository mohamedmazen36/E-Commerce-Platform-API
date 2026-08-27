using ECommercePlatform.DataAccess.Context;
using ECommercePlatform.DataAccess.Entities;
using ECommercePlatform.DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommercePlatform.DataAccess.Repositories.Implementations
{
    public class WishlistRepository : IWishlistRepository
    {
        private readonly ECommercePlatformDbContext _context;

        public WishlistRepository(ECommercePlatformDbContext context)
        {
            _context = context;
        }

        public async Task<List<Wishlist>> GetAllAsync()
        {
            return await _context.Wishlists
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Wishlist?> GetByIdAsync(long wishlistId)
        {
            return await _context.Wishlists.FindAsync(wishlistId);
        }

        public async Task<Wishlist?> GetByUserIdAsync(long userId)
        {
            return await _context.Wishlists
                .AsNoTracking()
                .FirstOrDefaultAsync(w => w.UserId == userId);
        }

        public async Task AddAsync(Wishlist wishlist)
        {
            await _context.Wishlists.AddAsync(wishlist);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Wishlist wishlist)
        {
            _context.Wishlists.Remove(wishlist);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> ExistsByUserIdAsync(long userId)
        {
            return await _context.Wishlists
                .AnyAsync(w => w.UserId == userId);
        }
    }
}