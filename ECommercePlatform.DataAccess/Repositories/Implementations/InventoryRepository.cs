using ECommercePlatform.DataAccess.Context;
using ECommercePlatform.DataAccess.Entities;
using ECommercePlatform.DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommercePlatform.DataAccess.Repositories.Implementations
{
    public class InventoryRepository : IInventoryRepository
    {
        private readonly ECommercePlatformDbContext _context;

        public InventoryRepository(ECommercePlatformDbContext context)
        {
            _context = context;
        }

        public async Task<Inventory?> GetByIdAsync(long id)
        {
            if (id <= 0)
                return null;

            return await _context.Inventories.FindAsync(id);
        }

        public async Task<Inventory?> GetByVariantAndWarehouseAsync(long productVariantId, int warehouseId)
        {
            if (productVariantId <= 0 || warehouseId <= 0)
                return null;

            return await _context.Inventories
                .AsNoTracking()
                .FirstOrDefaultAsync(i => i.ProductVariantId == productVariantId && i.WarehouseId == warehouseId);
        }

        public async Task<List<Inventory>> GetByVariantIdAsync(long productVariantId)
        {
            if (productVariantId <= 0)
                return new List<Inventory>();

            return await _context.Inventories
                .AsNoTracking()
                .Where(i => i.ProductVariantId == productVariantId)
                .ToListAsync();
        }

        public async Task AddAsync(Inventory inventory)
        {
            if (inventory == null)
                return;

            await _context.Inventories.AddAsync(inventory);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Inventory inventory)
        {
            if (inventory == null)
                return;

            _context.Inventories.Update(inventory);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> DeleteAsync(Inventory inventory)
        {
            if (inventory == null)
                return false;

            _context.Inventories.Remove(inventory);
            var rowsAffected = await _context.SaveChangesAsync();
            return rowsAffected > 0;
        }
    }
}