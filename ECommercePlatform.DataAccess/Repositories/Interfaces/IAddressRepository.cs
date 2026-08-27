using ECommercePlatform.DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.DataAccess.Repositories.Interfaces
{
    public interface IAddressRepository
    {
        Task<List<Address>> GetAllAsync();
        Task<List<Address>> GetAllByUserIdAsync(long userId);

        Task<Address?> GetByIdAsync(long addressId);

        Task AddAsync(Address address);

        Task UpdateAsync(Address address);

        Task DeleteAsync(long addressId);

        Task UnsetDefaultAddressesAsync(long userId);
    }
}
