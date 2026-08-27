using ECommercePlatform.Business.DTOs.Inventory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.Business.Services.Interfaces
{
    public interface IInventoryService
    {
        Task<InventoryDto?> GetByIdAsync(long id);

        Task<InventoryDto?> GetByVariantAndWarehouseAsync(long productVariantId, int warehouseId);

        Task<List<InventoryDto>> GetByVariantIdAsync(long productVariantId);

        Task<InventoryDto?> AddAsync(InventoryRequestDto dto);

        Task<bool> UpdateAsync(long id, InventoryRequestDto dto);

        Task<bool> DeleteAsync(long id);
    }
}
