using System.Text.Json;
using ECommercePlatform.Business.DTOs.Payments;
using ECommercePlatform.Business.Services.Interfaces;
using ECommercePlatform.DataAccess.Entities;
using ECommercePlatform.DataAccess.Repositories.Interfaces;

namespace ECommercePlatform.Business.Services.Implementations
{
    public class PaymentService : IPaymentService
    {
        private readonly IPaymentRepository _repository;
        private readonly IOrderRepository _orderRepository;
        private readonly IAuditLogService _auditLogService;

        public PaymentService(
            IPaymentRepository repository,
            IOrderRepository orderRepository,
            IAuditLogService auditLogService)
        {
            _repository = repository;
            _orderRepository = orderRepository;
            _auditLogService = auditLogService;
        }

        public async Task<List<PaymentDto>> GetAllAsync()
        {
            var items = await _repository.GetAllAsync();
            return items.Select(MapToDto).ToList();
        }

        public async Task<PaymentDto?> GetByIdAsync(long id)
        {
            if (id <= 0)
                return null;

            var payment = await _repository.GetByIdAsync(id);
            if (payment == null)
                return null;

            return MapToDto(payment);
        }

        public async Task<List<PaymentDto>> GetByOrderIdAsync(long orderId)
        {
            if (orderId <= 0)
                return new List<PaymentDto>();

            var items = await _repository.GetByOrderIdAsync(orderId);
            return items.Select(MapToDto).ToList();
        }

        public async Task<PaymentDto?> AddAsync(CreatePaymentDto dto)
        {
            if (dto == null || dto.OrderId <= 0)
                return null;

            // CK_Payments_Amount: Amount > 0
            if (dto.Amount <= 0)
                return null;

            var order = await _orderRepository.GetByIdAsync(dto.OrderId);
            if (order == null)
                return null;

            var payment = new Payment
            {
                OrderId = dto.OrderId,
                PaymentMethod = dto.PaymentMethod,
                Status = dto.Status,
                Amount = dto.Amount,
                CurrencyCode = string.IsNullOrWhiteSpace(dto.CurrencyCode) ? "EGP" : dto.CurrencyCode,
                ProviderName = dto.ProviderName,
                IdempotencyKey = dto.IdempotencyKey,
                CreatedAt = DateTime.UtcNow
            };

            await _repository.AddAsync(payment);

            await _auditLogService.LogAsync(
                userId: null,
                action: "CreatePayment",
                entityName: "Payment",
                entityId: (int)payment.PaymentId,
                oldValues: null,
                newValues: JsonSerializer.Serialize(dto)
            );

            return MapToDto(payment);
        }

        public async Task<bool> UpdateStatusAsync(long id, UpdatePaymentStatusDto dto)
        {
            if (id <= 0 || dto == null)
                return false;

            var payment = await _repository.GetByIdAsync(id);
            if (payment == null)
                return false;

            var oldValues = JsonSerializer.Serialize(MapToDto(payment));

            payment.Status = dto.Status;
            payment.CompletedAt = dto.CompletedAt ?? (dto.Status == 2 ? DateTime.UtcNow : null); // 2 = Completed

            await _repository.UpdateAsync(payment);

            await _auditLogService.LogAsync(
                userId: null,
                action: "UpdatePaymentStatus",
                entityName: "Payment",
                entityId: (int)payment.PaymentId,
                oldValues: oldValues,
                newValues: JsonSerializer.Serialize(dto)
            );

            return true;
        }

        private static PaymentDto MapToDto(Payment payment) => new()
        {
            PaymentId = payment.PaymentId,
            OrderId = payment.OrderId,
            PaymentMethod = payment.PaymentMethod,
            Status = payment.Status,
            Amount = payment.Amount,
            CurrencyCode = payment.CurrencyCode,
            ProviderName = payment.ProviderName,
            IdempotencyKey = payment.IdempotencyKey,
            CreatedAt = payment.CreatedAt,
            CompletedAt = payment.CompletedAt
        };
    }
}