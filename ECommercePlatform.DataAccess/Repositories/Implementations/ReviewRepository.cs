using ECommercePlatform.DataAccess.Context;
using ECommercePlatform.DataAccess.Entities;
using ECommercePlatform.DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommercePlatform.DataAccess.Repositories.Implementations
{
    public class ReviewRepository : IReviewRepository
    {
        private readonly ECommercePlatformDbContext _context;

        public ReviewRepository(ECommercePlatformDbContext context)
        {
            _context = context;
        }

        public async Task<List<Review>> GetAllAsync()
        {
            return await _context.Reviews
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Review?> GetByIdAsync(long id)
        {
            if (id <= 0)
                return null;

            return await _context.Reviews.FindAsync(id);
        }

        public async Task<List<Review>> GetByProductIdAsync(long productId)
        {
            if (productId <= 0)
                return new List<Review>();

            return await _context.Reviews
                .AsNoTracking()
                .Where(r => r.ProductId == productId)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        public async Task<List<Review>> GetByUserIdAsync(long userId)
        {
            if (userId <= 0)
                return new List<Review>();

            return await _context.Reviews
                .AsNoTracking()
                .Where(r => r.UserId == userId)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        public async Task<Review?> GetByUserAndProductAsync(long userId, long productId)
        {
            if (userId <= 0 || productId <= 0)
                return null;

            return await _context.Reviews
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.UserId == userId && r.ProductId == productId);
        }

        public async Task AddAsync(Review review)
        {
            if (review == null)
                return;

            await _context.Reviews.AddAsync(review);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Review review)
        {
            if (review == null)
                return;

            _context.Reviews.Update(review);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> DeleteAsync(Review review)
        {
            if (review == null)
                return false;

            _context.Reviews.Remove(review);
            var rowsAffected = await _context.SaveChangesAsync();
            return rowsAffected > 0;
        }
    }
}