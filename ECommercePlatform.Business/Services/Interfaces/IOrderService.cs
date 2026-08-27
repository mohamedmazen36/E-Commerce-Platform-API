using ECommercePlatform.Business.DTOs.Orders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.Business.Services.Interfaces
{
    public interface IOrderService
    {
        Task<List<OrderDto>> GetAllAsync();
        Task<List<OrderDto>> GetByUserIdAsync(long userId);
        Task<OrderDto?> GetByIdAsync(long orderId);
        Task<OrderDto?> GetByOrderNumberAsync(string orderNumber);
        Task<OrderDto> CreateAsync(CreateOrderDto dto, int currentUserId);
        Task UpdateAsync(long orderId, CreateOrderDto dto, int currentUserId);
        Task DeleteAsync(long orderId, int currentUserId);
    }
}
