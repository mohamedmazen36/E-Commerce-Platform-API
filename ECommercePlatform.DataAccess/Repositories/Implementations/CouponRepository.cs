using ECommercePlatform.DataAccess.Context;
using ECommercePlatform.DataAccess.Entities;
using ECommercePlatform.DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommercePlatform.DataAccess.Repositories.Implementations
{
    public class CouponRepository : ICouponRepository
    {
        private readonly ECommercePlatformDbContext _context;

        public CouponRepository(ECommercePlatformDbContext context)
        {
            _context = context;
        }

        public async Task<List<Coupon>> GetAllAsync()
        {
            return await _context.Coupons
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Coupon?> GetByIdAsync(long id)
        {
            if (id <= 0)
                return null;

            return await _context.Coupons.FindAsync(id);
        }

        public async Task<Coupon?> GetByCodeAsync(string code)
        {
            if (string.IsNullOrWhiteSpace(code))
                return null;

            return await _context.Coupons
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Code == code);
        }

        public async Task AddAsync(Coupon coupon)
        {
            if (coupon == null)
                return;

            await _context.Coupons.AddAsync(coupon);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Coupon coupon)
        {
            if (coupon == null)
                return;

            _context.Coupons.Update(coupon);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> DeleteAsync(Coupon coupon)
        {
            if (coupon == null)
                return false;

            _context.Coupons.Remove(coupon);
            var rowsAffected = await _context.SaveChangesAsync();
            return rowsAffected > 0;
        }
    }
}