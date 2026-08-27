using ECommercePlatform.Business.DTOs.Warehouses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.Business.Services.Interfaces
{
    public interface IWarehouseService
    {
        Task<List<WarehouseDto>> GetAllAsync();

        Task<WarehouseDto?> GetByIdAsync(int id);

        Task<WarehouseDto?> GetByCodeAsync(string code);

        Task<WarehouseDto?> AddAsync(WarehouseRequestDto dto);

        Task<bool> UpdateAsync(int id, WarehouseRequestDto dto);

        Task<bool> DeleteAsync(int id);
    }
}
