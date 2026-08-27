using System.Text.Json;
using ECommercePlatform.Business.DTOs.Addresses;
using ECommercePlatform.Business.Services.Interfaces;
using ECommercePlatform.DataAccess.Entities;
using ECommercePlatform.DataAccess.Repositories.Interfaces;

namespace ECommercePlatform.Business.Services.Implementations
{
    public class AddressService : IAddressService
    {
        private readonly IAddressRepository _addressRepository;
        private readonly IAuditLogService _auditLogService;

        public AddressService(
            IAddressRepository addressRepository,
            IAuditLogService auditLogService)
        {
            _addressRepository = addressRepository;
            _auditLogService = auditLogService;
        }
        public async Task<List<AddressDto>> GetAllAsync()
        {
            var addresses = await _addressRepository.GetAllAsync();
            return addresses.Select(MapToDto).ToList();
        }
        public async Task<List<AddressDto>> GetUserAddressesAsync(long userId)
        {
            var addresses = await _addressRepository.GetAllByUserIdAsync(userId);

            return addresses.Select(MapToDto).ToList();
        }

        public async Task<AddressDto?> GetByIdAsync(long addressId)
        {
            var address = await _addressRepository.GetByIdAsync(addressId);
            return address == null ? null : MapToDto(address);
        }

        public async Task<AddressDto> CreateAsync(CreateAddressDto dto)
        {
            if (dto.IsDefault)
            {
                await _addressRepository.UnsetDefaultAddressesAsync(dto.UserId);
            }

            var address = new Address
            {
                UserId = dto.UserId,
                AddressType = dto.AddressType,
                FullName = dto.FullName,
                PhoneNumber = dto.PhoneNumber,
                Country = dto.Country,
                City = dto.City,
                State = dto.State,
                Street = dto.Street,
                BuildingNumber = dto.BuildingNumber,
                ApartmentNumber = dto.ApartmentNumber,
                PostalCode = dto.PostalCode,
                IsDefault = dto.IsDefault,
                CreatedAt = DateTime.UtcNow
            };

            await _addressRepository.AddAsync(address);

            // Audit Log
            await _auditLogService.LogAsync(
                userId: dto.UserId,
                action: "CreateAddress",
                entityName: "Address",
                entityId: address.AddressId,
                oldValues: null,
                newValues: JsonSerializer.Serialize(dto)
            );

            return MapToDto(address);
        }

        public async Task<AddressDto?> UpdateAsync(long addressId, CreateAddressDto dto)
        {
            var address = await _addressRepository.GetByIdAsync(addressId);
            if (address == null) return null;

            var oldValues = JsonSerializer.Serialize(MapToDto(address));

            if (dto.IsDefault && !address.IsDefault)
            {
                await _addressRepository.UnsetDefaultAddressesAsync(address.UserId);
            }

            address.UserId = dto.UserId;
            address.AddressType = dto.AddressType;
            address.FullName = dto.FullName;
            address.PhoneNumber = dto.PhoneNumber;
            address.Country = dto.Country;
            address.City = dto.City;
            address.State = dto.State;
            address.Street = dto.Street;
            address.BuildingNumber = dto.BuildingNumber;
            address.ApartmentNumber = dto.ApartmentNumber;
            address.PostalCode = dto.PostalCode;
            address.IsDefault = dto.IsDefault;
            address.UpdatedAt = DateTime.UtcNow;

            await _addressRepository.UpdateAsync(address);

            // Audit Log
            await _auditLogService.LogAsync(
                userId: address.UserId,
                action: "UpdateAddress",
                entityName: "Address",
                entityId: address.AddressId,
                oldValues: oldValues,
                newValues: JsonSerializer.Serialize(dto)
            );

            return MapToDto(address);
        }

        public async Task<bool> DeleteAsync(long addressId)
        {
            var address = await _addressRepository.GetByIdAsync(addressId);
            if (address == null) return false;

            var oldValues = JsonSerializer.Serialize(MapToDto(address));

            await _addressRepository.DeleteAsync(addressId);

            // Audit Log
            await _auditLogService.LogAsync(
                userId: address.UserId,
                action: "DeleteAddress",
                entityName: "Address",
                entityId: addressId,
                oldValues: oldValues,
                newValues: null
            );

            return true;
        }

        private static AddressDto MapToDto(Address address)
        {
            return new AddressDto
            {
                AddressId = address.AddressId,
                UserId = address.UserId,
                AddressType = address.AddressType,
                FullName = address.FullName,
                PhoneNumber = address.PhoneNumber,
                Country = address.Country,
                City = address.City,
                State = address.State,
                Street = address.Street,
                BuildingNumber = address.BuildingNumber,
                ApartmentNumber = address.ApartmentNumber,
                PostalCode = address.PostalCode,
                IsDefault = address.IsDefault,
                CreatedAt = address.CreatedAt,
                UpdatedAt = address.UpdatedAt
            };
        }
    }
}