using ECommercePlatform.DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.DataAccess.Repositories.Interfaces
{
    public interface IOrderAddressRepository
    {
        Task<List<OrderAddress>> GetAllAsync();
        Task<List<OrderAddress>> GetByOrderIdAsync(long orderId);
        Task<OrderAddress?> GetByIdAsync(long orderAddressId);
        Task<OrderAddress?> GetByOrderAndTypeAsync(long orderId, byte addressType);
        Task AddAsync(OrderAddress orderAddress);
        Task UpdateAsync(OrderAddress orderAddress);
        Task DeleteAsync(OrderAddress orderAddress);
        Task<bool> ExistsByOrderAndTypeAsync(long orderId, byte addressType, long? excludeId = null);
    }
}
