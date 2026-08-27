using ECommercePlatform.DataAccess.Context;
using ECommercePlatform.DataAccess.Entities;
using ECommercePlatform.DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommercePlatform.DataAccess.Repositories.Implementations
{
    public class ShipmentTrackingEventRepository : IShipmentTrackingEventRepository
    {
        private readonly ECommercePlatformDbContext _context;

        public ShipmentTrackingEventRepository(ECommercePlatformDbContext context)
        {
            _context = context;
        }

        public async Task<List<ShipmentTrackingEvent>> GetAllAsync()
        {
            return await _context.ShipmentTrackingEvents
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<ShipmentTrackingEvent?> GetByIdAsync(long id)
        {
            if (id <= 0)
                return null;

            return await _context.ShipmentTrackingEvents.FindAsync(id);
        }

        public async Task<List<ShipmentTrackingEvent>> GetByShipmentIdAsync(long shipmentId)
        {
            if (shipmentId <= 0)
                return new List<ShipmentTrackingEvent>();

            return await _context.ShipmentTrackingEvents
                .AsNoTracking()
                .Where(e => e.ShipmentId == shipmentId)
                .OrderByDescending(e => e.EventAt)
                .ToListAsync();
        }

        public async Task AddAsync(ShipmentTrackingEvent trackingEvent)
        {
            if (trackingEvent == null)
                return;

            await _context.ShipmentTrackingEvents.AddAsync(trackingEvent);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(ShipmentTrackingEvent trackingEvent)
        {
            if (trackingEvent == null)
                return;

            _context.ShipmentTrackingEvents.Update(trackingEvent);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> DeleteAsync(ShipmentTrackingEvent trackingEvent)
        {
            if (trackingEvent == null)
                return false;

            _context.ShipmentTrackingEvents.Remove(trackingEvent);
            var rowsAffected = await _context.SaveChangesAsync();
            return rowsAffected > 0;
        }
    }
}