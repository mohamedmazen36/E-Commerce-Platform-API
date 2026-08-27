using ECommercePlatform.DataAccess.Context;
using ECommercePlatform.DataAccess.Entities;
using ECommercePlatform.DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommercePlatform.DataAccess.Repositories.Implementations
{
    public class WarehouseRepository : IWarehouseRepository
    {
        private readonly ECommercePlatformDbContext _context;

        public WarehouseRepository(ECommercePlatformDbContext context)
        {
            _context = context;
        }

        public async Task<List<Warehouse>> GetAllAsync()
        {
            return await _context.Warehouses
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Warehouse?> GetByIdAsync(int id)
        {
            if (id <= 0)
                return null;

            return await _context.Warehouses.FindAsync(id);
        }

        public async Task<Warehouse?> GetByCodeAsync(string code)
        {
            if (string.IsNullOrWhiteSpace(code))
                return null;

            return await _context.Warehouses
                .AsNoTracking()
                .FirstOrDefaultAsync(w => w.Code == code);
        }

        public async Task AddAsync(Warehouse warehouse)
        {
            if (warehouse == null)
                return;

            await _context.Warehouses.AddAsync(warehouse);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Warehouse warehouse)
        {
            if (warehouse == null)
                return;

            _context.Warehouses.Update(warehouse);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> DeleteAsync(Warehouse warehouse)
        {
            if (warehouse == null)
                return false;

            _context.Warehouses.Remove(warehouse);
            var rowsAffected = await _context.SaveChangesAsync();
            return rowsAffected > 0;
        }
    }
}