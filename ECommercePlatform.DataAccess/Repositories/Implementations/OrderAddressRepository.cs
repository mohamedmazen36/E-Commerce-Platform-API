using ECommercePlatform.DataAccess.Context;
using ECommercePlatform.DataAccess.Entities;
using ECommercePlatform.DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommercePlatform.DataAccess.Repositories.Implementations
{
    public class OrderAddressRepository : IOrderAddressRepository
    {
        private readonly ECommercePlatformDbContext _context;

        public OrderAddressRepository(ECommercePlatformDbContext context)
        {
            _context = context;
        }

        public async Task<List<OrderAddress>> GetAllAsync()
        {
            return await _context.OrderAddresses
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<List<OrderAddress>> GetByOrderIdAsync(long orderId)
        {
            return await _context.OrderAddresses
                .Where(oa => oa.OrderId == orderId)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<OrderAddress?> GetByIdAsync(long orderAddressId)
        {
            return await _context.OrderAddresses.FindAsync(orderAddressId);
        }

        public async Task<OrderAddress?> GetByOrderAndTypeAsync(long orderId, byte addressType)
        {
            return await _context.OrderAddresses
                .AsNoTracking()
                .FirstOrDefaultAsync(oa => oa.OrderId == orderId && oa.AddressType == addressType);
        }

        public async Task AddAsync(OrderAddress orderAddress)
        {
            await _context.OrderAddresses.AddAsync(orderAddress);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(OrderAddress orderAddress)
        {
            _context.OrderAddresses.Update(orderAddress);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(OrderAddress orderAddress)
        {
            _context.OrderAddresses.Remove(orderAddress);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> ExistsByOrderAndTypeAsync(long orderId, byte addressType, long? excludeId = null)
        {
            return await _context.OrderAddresses
                .AnyAsync(oa => oa.OrderId == orderId && oa.AddressType == addressType && (!excludeId.HasValue || oa.OrderAddressId != excludeId.Value));
        }
    }
}