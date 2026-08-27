using ECommercePlatform.Business.DTOs.ShippingMethods;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.Business.Services.Interfaces
{
    public interface IShippingMethodService
    {
        Task<List<ShippingMethodDto>> GetAllAsync();

        Task<ShippingMethodDto?> GetByIdAsync(int id);

        Task<ShippingMethodDto?> AddAsync(ShippingMethodRequestDto dto);

        Task<bool> UpdateAsync(int id, ShippingMethodRequestDto dto);

        Task<bool> DeleteAsync(int id);
    }
}
