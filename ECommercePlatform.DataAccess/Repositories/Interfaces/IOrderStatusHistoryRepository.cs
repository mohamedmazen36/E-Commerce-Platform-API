using ECommercePlatform.DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.DataAccess.Repositories.Interfaces
{
    public interface IOrderStatusHistoryRepository
    {
        Task<OrderStatusHistory?> GetByIdAsync(long historyId);
        Task<List<OrderStatusHistory>> GetByOrderIdAsync(long orderId);
        Task AddAsync(OrderStatusHistory history);
    }
}
