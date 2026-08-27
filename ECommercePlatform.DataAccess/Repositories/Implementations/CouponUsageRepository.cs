using ECommercePlatform.DataAccess.Context;
using ECommercePlatform.DataAccess.Entities;
using ECommercePlatform.DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommercePlatform.DataAccess.Repositories.Implementations
{
    public class CouponUsageRepository : ICouponUsageRepository
    {
        private readonly ECommercePlatformDbContext _context;

        public CouponUsageRepository(ECommercePlatformDbContext context)
        {
            _context = context;
        }

        public async Task<CouponUsage?> GetByIdAsync(long id)
        {
            if (id <= 0)
                return null;

            return await _context.CouponUsages.FindAsync(id);
        }

        public async Task<CouponUsage?> GetByOrderIdAsync(long orderId)
        {
            if (orderId <= 0)
                return null;

            return await _context.CouponUsages
                .AsNoTracking()
                .FirstOrDefaultAsync(cu => cu.OrderId == orderId);
        }

        public async Task<List<CouponUsage>> GetByUserIdAsync(long userId)
        {
            if (userId <= 0)
                return new List<CouponUsage>();

            return await _context.CouponUsages
                .AsNoTracking()
                .Where(cu => cu.UserId == userId)
                .OrderByDescending(cu => cu.UsedAt)
                .ToListAsync();
        }

        public async Task AddAsync(CouponUsage couponUsage)
        {
            if (couponUsage == null)
                return;

            await _context.CouponUsages.AddAsync(couponUsage);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> DeleteAsync(CouponUsage couponUsage)
        {
            if (couponUsage == null)
                return false;

            _context.CouponUsages.Remove(couponUsage);
            var rowsAffected = await _context.SaveChangesAsync();
            return rowsAffected > 0;
        }
    }
}