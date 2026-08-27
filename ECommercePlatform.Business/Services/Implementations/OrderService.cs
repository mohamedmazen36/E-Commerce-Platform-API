using ECommercePlatform.Business.DTOs.Orders;
using ECommercePlatform.Business.Services.Interfaces;
using ECommercePlatform.DataAccess.Entities;
using ECommercePlatform.DataAccess.Repositories.Interfaces;

namespace ECommercePlatform.Business.Services.Implementations
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IUserRepository _userRepository;
        private readonly IAuditLogRepository _auditLogRepository;

        public OrderService(
            IOrderRepository orderRepository,
            IUserRepository userRepository,
            IAuditLogRepository auditLogRepository)
        {
            _orderRepository = orderRepository;
            _userRepository = userRepository;
            _auditLogRepository = auditLogRepository;
        }

        public async Task<List<OrderDto>> GetAllAsync()
        {
            var orders = await _orderRepository.GetAllAsync();
            return orders.Select(MapToDto).ToList();
        }

        public async Task<List<OrderDto>> GetByUserIdAsync(long userId)
        {
            var orders = await _orderRepository.GetByUserIdAsync(userId);
            return orders.Select(MapToDto).ToList();
        }

        public async Task<OrderDto?> GetByIdAsync(long orderId)
        {
            var order = await _orderRepository.GetByIdAsync(orderId);
            return order == null ? null : MapToDto(order);
        }

        public async Task<OrderDto?> GetByOrderNumberAsync(string orderNumber)
        {
            var order = await _orderRepository.GetByOrderNumberAsync(orderNumber);
            return order == null ? null : MapToDto(order);
        }

        public async Task<OrderDto> CreateAsync(CreateOrderDto dto, int currentUserId)
        {
            // تحويل الـ UserId لـ int لتوافق الـ UserRepository
            var userExists = await _userRepository.GetByIdAsync((int)dto.UserId);
            if (userExists == null)
            {
                throw new KeyNotFoundException($"User with ID {dto.UserId} not found.");
            }

            if (await _orderRepository.ExistsByOrderNumberAsync(dto.OrderNumber))
            {
                throw new InvalidOperationException($"Order number '{dto.OrderNumber}' is already in use.");
            }

            if (dto.DiscountAmount > dto.Subtotal)
            {
                throw new InvalidOperationException("Discount amount cannot be greater than subtotal.");
            }

            var order = new Order
            {
                UserId = dto.UserId,
                OrderNumber = dto.OrderNumber,
                Status = dto.Status,
                Subtotal = dto.Subtotal,
                DiscountAmount = dto.DiscountAmount,
                ShippingAmount = dto.ShippingAmount,
                TaxAmount = dto.TaxAmount,
                CurrencyCode = string.IsNullOrWhiteSpace(dto.CurrencyCode) ? "EGP" : dto.CurrencyCode,
                Notes = dto.Notes,
                CreatedAt = DateTime.UtcNow
            };

            await _orderRepository.AddAsync(order);

            await _auditLogRepository.AddAsync(new AuditLog
            {
                UserId = currentUserId,
                Action = "CREATE",
                EntityName = "Orders",
                EntityId = (int)order.OrderId,
                NewValues = $"OrderNumber: {order.OrderNumber}, UserId: {order.UserId}",
                CreatedAt = DateTime.UtcNow
            });

            return MapToDto(order);
        }

        public async Task UpdateAsync(long orderId, CreateOrderDto dto, int currentUserId)
        {
            var order = await _orderRepository.GetByIdAsync(orderId);
            if (order == null)
            {
                throw new KeyNotFoundException($"Order with ID {orderId} not found.");
            }

            if (await _orderRepository.ExistsByOrderNumberAsync(dto.OrderNumber, orderId))
            {
                throw new InvalidOperationException($"Order number '{dto.OrderNumber}' is already in use.");
            }

            if (dto.DiscountAmount > dto.Subtotal)
            {
                throw new InvalidOperationException("Discount amount cannot be greater than subtotal.");
            }

            var oldValues = $"OrderNumber: {order.OrderNumber}, Status: {order.Status}, Subtotal: {order.Subtotal}";

            order.UserId = dto.UserId;
            order.OrderNumber = dto.OrderNumber;
            order.Status = dto.Status;
            order.Subtotal = dto.Subtotal;
            order.DiscountAmount = dto.DiscountAmount;
            order.ShippingAmount = dto.ShippingAmount;
            order.TaxAmount = dto.TaxAmount;
            order.CurrencyCode = dto.CurrencyCode;
            order.Notes = dto.Notes;
            order.UpdatedAt = DateTime.UtcNow;

            await _orderRepository.UpdateAsync(order);

            await _auditLogRepository.AddAsync(new AuditLog
            {
                UserId = currentUserId,
                Action = "UPDATE",
                EntityName = "Orders",
                EntityId = (int)orderId,
                OldValues = oldValues,
                NewValues = $"OrderNumber: {order.OrderNumber}, Status: {order.Status}, Subtotal: {order.Subtotal}",
                CreatedAt = DateTime.UtcNow
            });
        }

        public async Task DeleteAsync(long orderId, int currentUserId)
        {
            var order = await _orderRepository.GetByIdAsync(orderId);
            if (order == null)
            {
                throw new KeyNotFoundException($"Order with ID {orderId} not found.");
            }

            await _orderRepository.DeleteAsync(order);

            await _auditLogRepository.AddAsync(new AuditLog
            {
                UserId = currentUserId,
                Action = "DELETE",
                EntityName = "Orders",
                EntityId = (int)orderId,
                OldValues = $"OrderNumber: {order.OrderNumber}, UserId: {order.UserId}",
                CreatedAt = DateTime.UtcNow
            });
        }

        private static OrderDto MapToDto(Order order) => new()
        {
            OrderId = order.OrderId,
            UserId = order.UserId,
            OrderNumber = order.OrderNumber,
            Status = order.Status,
            Subtotal = order.Subtotal,
            DiscountAmount = order.DiscountAmount,
            ShippingAmount = order.ShippingAmount,
            TaxAmount = order.TaxAmount,
            TotalAmount = order.Subtotal - order.DiscountAmount + order.ShippingAmount + order.TaxAmount,
            CurrencyCode = order.CurrencyCode,
            Notes = order.Notes,
            CreatedAt = order.CreatedAt,
            UpdatedAt = order.UpdatedAt
        };
    }
}