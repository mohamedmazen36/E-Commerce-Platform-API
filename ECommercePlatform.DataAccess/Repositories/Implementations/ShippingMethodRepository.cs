using ECommercePlatform.DataAccess.Context;
using ECommercePlatform.DataAccess.Entities;
using ECommercePlatform.DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommercePlatform.DataAccess.Repositories.Implementations
{
    public class ShippingMethodRepository : IShippingMethodRepository
    {
        private readonly ECommercePlatformDbContext _context;

        public ShippingMethodRepository(ECommercePlatformDbContext context)
        {
            _context = context;
        }

        public async Task<List<ShippingMethod>> GetAllAsync()
        {
            return await _context.ShippingMethods
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<ShippingMethod?> GetByIdAsync(int id)
        {
            if (id <= 0)
                return null;

            return await _context.ShippingMethods.FindAsync(id);
        }

        public async Task<ShippingMethod?> GetByNameAsync(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return null;

            return await _context.ShippingMethods
                .AsNoTracking()
                .FirstOrDefaultAsync(sm => sm.Name == name);
        }

        public async Task AddAsync(ShippingMethod shippingMethod)
        {
            if (shippingMethod == null)
                return;

            await _context.ShippingMethods.AddAsync(shippingMethod);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(ShippingMethod shippingMethod)
        {
            if (shippingMethod == null)
                return;

            _context.ShippingMethods.Update(shippingMethod);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> DeleteAsync(ShippingMethod shippingMethod)
        {
            if (shippingMethod == null)
                return false;

            _context.ShippingMethods.Remove(shippingMethod);
            var rowsAffected = await _context.SaveChangesAsync();
            return rowsAffected > 0;
        }
    }
}