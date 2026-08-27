using ECommercePlatform.Business.DTOs.OrderAddresses;
using ECommercePlatform.Business.Services.Interfaces;
using ECommercePlatform.DataAccess.Entities;
using ECommercePlatform.DataAccess.Repositories.Interfaces;

namespace ECommercePlatform.Business.Services.Implementations
{
    public class OrderAddressService : IOrderAddressService
    {
        private readonly IOrderAddressRepository _orderAddressRepository;
        private readonly IOrderRepository _orderRepository;
        private readonly IAuditLogRepository _auditLogRepository;

        public OrderAddressService(
            IOrderAddressRepository orderAddressRepository,
            IOrderRepository orderRepository,
            IAuditLogRepository auditLogRepository)
        {
            _orderAddressRepository = orderAddressRepository;
            _orderRepository = orderRepository;
            _auditLogRepository = auditLogRepository;
        }

        public async Task<List<OrderAddressDto>> GetAllAsync()
        {
            var addresses = await _orderAddressRepository.GetAllAsync();
            return addresses.Select(MapToDto).ToList();
        }

        public async Task<List<OrderAddressDto>> GetByOrderIdAsync(long orderId)
        {
            var addresses = await _orderAddressRepository.GetByOrderIdAsync(orderId);
            return addresses.Select(MapToDto).ToList();
        }

        public async Task<OrderAddressDto?> GetByIdAsync(long orderAddressId)
        {
            var address = await _orderAddressRepository.GetByIdAsync(orderAddressId);
            return address == null ? null : MapToDto(address);
        }

        public async Task<OrderAddressDto> CreateAsync(CreateOrderAddressDto dto, int currentUserId)
        {
            var orderExists = await _orderRepository.GetByIdAsync(dto.OrderId);
            if (orderExists == null)
            {
                throw new KeyNotFoundException($"Order with ID {dto.OrderId} not found.");
            }

            if (await _orderAddressRepository.ExistsByOrderAndTypeAsync(dto.OrderId, dto.AddressType))
            {
                throw new InvalidOperationException($"An address with type '{dto.AddressType}' already exists for Order ID {dto.OrderId}.");
            }

            var address = new OrderAddress
            {
                OrderId = dto.OrderId,
                AddressType = dto.AddressType,
                FullName = dto.FullName,
                PhoneNumber = dto.PhoneNumber,
                Country = dto.Country,
                City = dto.City,
                State = dto.State,
                Street = dto.Street,
                BuildingNumber = dto.BuildingNumber,
                ApartmentNumber = dto.ApartmentNumber,
                PostalCode = dto.PostalCode
            };

            await _orderAddressRepository.AddAsync(address);

            await _auditLogRepository.AddAsync(new AuditLog
            {
                UserId = currentUserId,
                Action = "CREATE",
                EntityName = "OrderAddresses",
                EntityId = (int)address.OrderAddressId,
                NewValues = $"OrderId: {address.OrderId}, Type: {address.AddressType}, FullName: {address.FullName}",
                CreatedAt = DateTime.UtcNow
            });

            return MapToDto(address);
        }

        public async Task UpdateAsync(long orderAddressId, CreateOrderAddressDto dto, int currentUserId)
        {
            var address = await _orderAddressRepository.GetByIdAsync(orderAddressId);
            if (address == null)
            {
                throw new KeyNotFoundException($"Order address with ID {orderAddressId} not found.");
            }

            if (await _orderAddressRepository.ExistsByOrderAndTypeAsync(dto.OrderId, dto.AddressType, orderAddressId))
            {
                throw new InvalidOperationException($"An address with type '{dto.AddressType}' already exists for Order ID {dto.OrderId}.");
            }

            var oldValues = $"OrderId: {address.OrderId}, Type: {address.AddressType}, FullName: {address.FullName}";

            address.OrderId = dto.OrderId;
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

            await _orderAddressRepository.UpdateAsync(address);

            await _auditLogRepository.AddAsync(new AuditLog
            {
                UserId = currentUserId,
                Action = "UPDATE",
                EntityName = "OrderAddresses",
                EntityId = (int)orderAddressId,
                OldValues = oldValues,
                NewValues = $"OrderId: {address.OrderId}, Type: {address.AddressType}, FullName: {address.FullName}",
                CreatedAt = DateTime.UtcNow
            });
        }

        public async Task DeleteAsync(long orderAddressId, int currentUserId)
        {
            var address = await _orderAddressRepository.GetByIdAsync(orderAddressId);
            if (address == null)
            {
                throw new KeyNotFoundException($"Order address with ID {orderAddressId} not found.");
            }

            await _orderAddressRepository.DeleteAsync(address);

            await _auditLogRepository.AddAsync(new AuditLog
            {
                UserId = currentUserId,
                Action = "DELETE",
                EntityName = "OrderAddresses",
                EntityId = (int)orderAddressId,
                OldValues = $"OrderId: {address.OrderId}, Type: {address.AddressType}, FullName: {address.FullName}",
                CreatedAt = DateTime.UtcNow
            });
        }

        private static OrderAddressDto MapToDto(OrderAddress address) => new()
        {
            OrderAddressId = address.OrderAddressId,
            OrderId = address.OrderId,
            AddressType = address.AddressType,
            FullName = address.FullName,
            PhoneNumber = address.PhoneNumber,
            Country = address.Country,
            City = address.City,
            State = address.State,
            Street = address.Street,
            BuildingNumber = address.BuildingNumber,
            ApartmentNumber = address.ApartmentNumber,
            PostalCode = address.PostalCode
        };
    }
}