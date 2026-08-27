using ECommercePlatform.DataAccess.Context;
using ECommercePlatform.DataAccess.Entities;
using ECommercePlatform.DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommercePlatform.DataAccess.Repositories.Implementations
{
    public class InventoryReservationRepository : IInventoryReservationRepository
    {
        private readonly ECommercePlatformDbContext _context;

        public InventoryReservationRepository(ECommercePlatformDbContext context)
        {
            _context = context;
        }

        public async Task<List<InventoryReservation>> GetAllAsync(int pageNumber = 1, int pageSize = 10)
        {
            pageNumber = pageNumber < 1 ? 1 : pageNumber;
            pageSize = pageSize < 1 ? 10 : pageSize;

            return await _context.InventoryReservations
                .AsNoTracking()
                .OrderByDescending(r => r.CreatedAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<InventoryReservation?> GetByIdAsync(long id)
        {
            if (id <= 0)
                return null;

            return await _context.InventoryReservations.FindAsync(id);
        }

        public async Task<List<InventoryReservation>> GetByInventoryIdAsync(long inventoryId)
        {
            if (inventoryId <= 0)
                return new List<InventoryReservation>();

            return await _context.InventoryReservations
                .AsNoTracking()
                .Where(r => r.InventoryId == inventoryId)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        public async Task<List<InventoryReservation>> GetByOrderIdAsync(long orderId)
        {
            if (orderId <= 0)
                return new List<InventoryReservation>();

            return await _context.InventoryReservations
                .AsNoTracking()
                .Where(r => r.OrderId == orderId)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        public async Task AddAsync(InventoryReservation reservation)
        {
            if (reservation == null)
                return;

            await _context.InventoryReservations.AddAsync(reservation);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(InventoryReservation reservation)
        {
            if (reservation == null)
                return;

            _context.InventoryReservations.Update(reservation);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> DeleteAsync(InventoryReservation reservation)
        {
            if (reservation == null)
                return false;

            _context.InventoryReservations.Remove(reservation);
            var rowsAffected = await _context.SaveChangesAsync();
            return rowsAffected > 0;
        }
    }
}