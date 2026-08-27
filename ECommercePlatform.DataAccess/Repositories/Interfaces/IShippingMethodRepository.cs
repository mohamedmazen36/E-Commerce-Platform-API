using ECommercePlatform.DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.DataAccess.Repositories.Interfaces
{
    public interface IShippingMethodRepository
    {
        Task<List<ShippingMethod>> GetAllAsync();

        Task<ShippingMethod?> GetByIdAsync(int id);

        Task<ShippingMethod?> GetByNameAsync(string name);

        Task AddAsync(ShippingMethod shippingMethod);

        Task UpdateAsync(ShippingMethod shippingMethod);

        Task<bool> DeleteAsync(ShippingMethod shippingMethod);
    }
}
