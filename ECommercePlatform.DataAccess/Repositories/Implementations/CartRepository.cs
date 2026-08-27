using ECommercePlatform.DataAccess.Context;
using ECommercePlatform.DataAccess.Entities;
using ECommercePlatform.DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommercePlatform.DataAccess.Repositories.Implementations
{
    public class CartRepository : ICartRepository
    {
        private readonly ECommercePlatformDbContext _context;

        public CartRepository(ECommercePlatformDbContext context)
        {
            _context = context;
        }

        public async Task<List<Cart>> GetAllAsync()
        {
            return await _context.Carts
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Cart?> GetByUserIdAsync(long userId)
        {
            return await _context.Carts
                .FirstOrDefaultAsync(c => c.UserId == userId);
        }

        public async Task<Cart?> GetByIdAsync(long cartId)
        {
            return await _context.Carts
                .FirstOrDefaultAsync(c => c.CartId == cartId);
        }

        public async Task AddAsync(Cart cart)
        {
            await _context.Carts.AddAsync(cart);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Cart cart)
        {
            _context.Carts.Update(cart);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Cart cart)
        {
            _context.Carts.Remove(cart);
            await _context.SaveChangesAsync();
        }
    }
}