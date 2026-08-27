using ECommercePlatform.Business.DTOs.OrderStatusHistory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.Business.Services.Interfaces
{
    public interface IOrderStatusHistoryService
    {
        Task<OrderStatusHistoryDto?> GetByIdAsync(long historyId);
        Task<List<OrderStatusHistoryDto>> GetByOrderIdAsync(long orderId);
        Task<OrderStatusHistoryDto> CreateAsync(CreateOrderStatusHistoryDto dto);
    }
}
