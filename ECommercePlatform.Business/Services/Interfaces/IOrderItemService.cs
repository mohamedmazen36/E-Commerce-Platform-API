using ECommercePlatform.Business.DTOs.OrderItem;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.Business.Services.Interfaces
{
    public interface IOrderItemService
    {
        Task<OrderItemDto?> GetByIdAsync(long orderItemId);
        Task<List<OrderItemDto>> GetByOrderIdAsync(long orderId);
        Task<OrderItemDto> CreateAsync(CreateOrderItemDto dto);
        Task<OrderItemDto?> UpdateAsync(long orderItemId, UpdateOrderItemDto dto);
        Task<bool> DeleteAsync(long orderItemId);
    }
}
