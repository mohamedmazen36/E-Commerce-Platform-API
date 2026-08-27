using ECommercePlatform.Business.DTOs.InventoryTransactions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.Business.Services.Interfaces
{
    public interface IInventoryTransactionService
    {
        Task<List<InventoryTransactionDto>> GetAllAsync(int pageNumber = 1, int pageSize = 10);

        Task<InventoryTransactionDto?> GetByIdAsync(long id);

        Task<List<InventoryTransactionDto>> GetByInventoryIdAsync(long inventoryId, int pageNumber = 1, int pageSize = 10);

        Task<InventoryTransactionDto?> AddAsync(InventoryTransactionRequestDto dto);
    }
}
