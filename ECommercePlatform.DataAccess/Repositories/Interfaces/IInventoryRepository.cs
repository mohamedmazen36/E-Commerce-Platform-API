using ECommercePlatform.DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.DataAccess.Repositories.Interfaces
{
    public interface IInventoryRepository
    {
        Task<Inventory?> GetByIdAsync(long id);

        Task<Inventory?> GetByVariantAndWarehouseAsync(long productVariantId, int warehouseId);

        Task<List<Inventory>> GetByVariantIdAsync(long productVariantId);

        Task AddAsync(Inventory inventory);

        Task UpdateAsync(Inventory inventory);

        Task<bool> DeleteAsync(Inventory inventory);
    }
}
