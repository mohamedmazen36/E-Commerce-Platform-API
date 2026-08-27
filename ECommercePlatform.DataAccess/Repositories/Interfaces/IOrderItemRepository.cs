using ECommercePlatform.DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.DataAccess.Repositories.Interfaces
{
    public interface IOrderItemRepository
    {
        Task<OrderItem?> GetByIdAsync(long orderItemId);
        Task<List<OrderItem>> GetByOrderIdAsync(long orderId);
        Task AddAsync(OrderItem orderItem);
        Task AddRangeAsync(IEnumerable<OrderItem> orderItems);
        Task UpdateAsync(OrderItem orderItem);
        Task DeleteAsync(OrderItem orderItem);
    }
}
