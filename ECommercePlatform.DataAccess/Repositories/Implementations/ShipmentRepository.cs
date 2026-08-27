using ECommercePlatform.DataAccess.Context;
using ECommercePlatform.DataAccess.Entities;
using ECommercePlatform.DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommercePlatform.DataAccess.Repositories.Implementations
{
    public class ShipmentRepository : IShipmentRepository
    {
        private readonly ECommercePlatformDbContext _context;

        public ShipmentRepository(ECommercePlatformDbContext context)
        {
            _context = context;
        }

        public async Task<List<Shipment>> GetAllAsync()
        {
            return await _context.Shipments
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Shipment?> GetByIdAsync(long id)
        {
            if (id <= 0)
                return null;

            return await _context.Shipments.FindAsync(id);
        }

        public async Task<List<Shipment>> GetByOrderIdAsync(long orderId)
        {
            if (orderId <= 0)
                return new List<Shipment>();

            return await _context.Shipments
                .AsNoTracking()
                .Where(s => s.OrderId == orderId)
                .ToListAsync();
        }

        public async Task AddAsync(Shipment shipment)
        {
            if (shipment == null)
                return;

            await _context.Shipments.AddAsync(shipment);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Shipment shipment)
        {
            if (shipment == null)
                return;

            _context.Shipments.Update(shipment);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> DeleteAsync(Shipment shipment)
        {
            if (shipment == null)
                return false;

            _context.Shipments.Remove(shipment);
            var rowsAffected = await _context.SaveChangesAsync();
            return rowsAffected > 0;
        }
    }
}