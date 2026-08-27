using ECommercePlatform.Business.DTOs.Addresses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.Business.Services.Interfaces
{
    public interface IAddressService
    {
        Task<List<AddressDto>> GetAllAsync();
        Task<List<AddressDto>> GetUserAddressesAsync(long userId);

        Task<AddressDto?> GetByIdAsync(long addressId);

        Task<AddressDto> CreateAsync(CreateAddressDto dto);

        Task<AddressDto?> UpdateAsync(long addressId, CreateAddressDto dto);

        Task<bool> DeleteAsync(long addressId);
    }
}
