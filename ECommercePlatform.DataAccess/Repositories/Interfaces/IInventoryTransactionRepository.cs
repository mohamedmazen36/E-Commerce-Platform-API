using ECommercePlatform.DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.DataAccess.Repositories.Interfaces
{
    public interface IInventoryTransactionRepository
    {
        Task<List<InventoryTransaction>> GetAllAsync(int pageNumber = 1, int pageSize = 10);

        Task<InventoryTransaction?> GetByIdAsync(long id);

        Task<List<InventoryTransaction>> GetByInventoryIdAsync(long inventoryId, int pageNumber = 1, int pageSize = 10);

        Task AddAsync(InventoryTransaction transaction);
    }
}
