using ECommercePlatform.DataAccess.Context;
using ECommercePlatform.DataAccess.Entities;
using ECommercePlatform.DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommercePlatform.DataAccess.Repositories.Implementations
{
    public class InventoryTransactionRepository : IInventoryTransactionRepository
    {
        private readonly ECommercePlatformDbContext _context;

        public InventoryTransactionRepository(ECommercePlatformDbContext context)
        {
            _context = context;
        }

        public async Task<List<InventoryTransaction>> GetAllAsync(int pageNumber = 1, int pageSize = 10)
        {
            pageNumber = pageNumber < 1 ? 1 : pageNumber;
            pageSize = pageSize < 1 ? 10 : pageSize;

            return await _context.InventoryTransactions
                .AsNoTracking()
                .OrderByDescending(t => t.CreatedAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<InventoryTransaction?> GetByIdAsync(long id)
        {
            if (id <= 0)
                return null;

            return await _context.InventoryTransactions.FindAsync(id);
        }

        public async Task<List<InventoryTransaction>> GetByInventoryIdAsync(long inventoryId, int pageNumber = 1, int pageSize = 10)
        {
            if (inventoryId <= 0)
                return new List<InventoryTransaction>();

            pageNumber = pageNumber < 1 ? 1 : pageNumber;
            pageSize = pageSize < 1 ? 10 : pageSize;

            return await _context.InventoryTransactions
                .AsNoTracking()
                .Where(t => t.InventoryId == inventoryId)
                .OrderByDescending(t => t.CreatedAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task AddAsync(InventoryTransaction transaction)
        {
            if (transaction == null)
                return;

            await _context.InventoryTransactions.AddAsync(transaction);
            await _context.SaveChangesAsync();
        }
    }
}