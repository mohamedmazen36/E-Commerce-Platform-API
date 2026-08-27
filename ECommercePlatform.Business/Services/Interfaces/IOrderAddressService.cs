using ECommercePlatform.Business.DTOs.OrderAddresses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.Business.Services.Interfaces
{
    public interface IOrderAddressService
    {
        Task<List<OrderAddressDto>> GetAllAsync();
        Task<List<OrderAddressDto>> GetByOrderIdAsync(long orderId);
        Task<OrderAddressDto?> GetByIdAsync(long orderAddressId);
        Task<OrderAddressDto> CreateAsync(CreateOrderAddressDto dto, int currentUserId);
        Task UpdateAsync(long orderAddressId, CreateOrderAddressDto dto, int currentUserId);
        Task DeleteAsync(long orderAddressId, int currentUserId);
    }
}
