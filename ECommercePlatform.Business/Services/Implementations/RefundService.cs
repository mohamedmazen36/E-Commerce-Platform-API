using System.Text.Json;
using ECommercePlatform.Business.DTOs.Refunds;
using ECommercePlatform.Business.Services.Interfaces;
using ECommercePlatform.DataAccess.Entities;
using ECommercePlatform.DataAccess.Repositories.Interfaces;

namespace ECommercePlatform.Business.Services.Implementations
{
    public class RefundService : IRefundService
    {
        private readonly IRefundRepository _repository;
        private readonly IPaymentRepository _paymentRepository;
        private readonly IUserRepository _userRepository;
        private readonly IAuditLogService _auditLogService;

        public RefundService(
            IRefundRepository repository,
            IPaymentRepository paymentRepository,
            IUserRepository userRepository,
            IAuditLogService auditLogService)
        {
            _repository = repository;
            _paymentRepository = paymentRepository;
            _userRepository = userRepository;
            _auditLogService = auditLogService;
        }

        public async Task<List<RefundDto>> GetAllAsync()
        {
            var items = await _repository.GetAllAsync();
            return items.Select(MapToDto).ToList();
        }

        public async Task<RefundDto?> GetByIdAsync(long id)
        {
            if (id <= 0)
                return null;

            var refund = await _repository.GetByIdAsync(id);
            if (refund == null)
                return null;

            return MapToDto(refund);
        }

        public async Task<List<RefundDto>> GetByPaymentIdAsync(long paymentId)
        {
            if (paymentId <= 0)
                return new List<RefundDto>();

            var items = await _repository.GetByPaymentIdAsync(paymentId);
            return items.Select(MapToDto).ToList();
        }

        public async Task<RefundDto?> AddAsync(CreateRefundDto dto)
        {
            if (dto == null || dto.PaymentId <= 0 || dto.Amount <= 0)
                return null;

            var payment = await _paymentRepository.GetByIdAsync(dto.PaymentId);
            if (payment == null)
                return null;

            if (dto.ProcessedByUserId.HasValue && dto.ProcessedByUserId > 0)
            {
                var user = await _userRepository.GetByIdAsync((int)dto.ProcessedByUserId.Value);
                if (user == null)
                    return null;
            }

            var refund = new Refund
            {
                PaymentId = dto.PaymentId,
                Amount = dto.Amount,
                Status = dto.Status,
                Reason = dto.Reason,
                ProviderRefundId = dto.ProviderRefundId,
                ProcessedByUserId = dto.ProcessedByUserId,
                CreatedAt = DateTime.UtcNow,
                ProcessedAt = dto.Status == 2 ? DateTime.UtcNow : null // 2 = Processed/Completed
            };

            await _repository.AddAsync(refund);

            await _auditLogService.LogAsync(
                userId: dto.ProcessedByUserId.HasValue ? (int?)dto.ProcessedByUserId.Value : null,
                action: "CreateRefund",
                entityName: "Refund",
                entityId: (int)refund.RefundId,
                oldValues: null,
                newValues: JsonSerializer.Serialize(dto)
            );

            return MapToDto(refund);
        }

        public async Task<bool> UpdateStatusAsync(long id, UpdateRefundStatusDto dto)
        {
            if (id <= 0 || dto == null)
                return false;

            var refund = await _repository.GetByIdAsync(id);
            if (refund == null)
                return false;

            if (dto.ProcessedByUserId.HasValue && dto.ProcessedByUserId > 0)
            {
                var user = await _userRepository.GetByIdAsync((int)dto.ProcessedByUserId.Value);
                if (user == null)
                    return false;
            }

            var oldValues = JsonSerializer.Serialize(MapToDto(refund));

            refund.Status = dto.Status;
            refund.ProviderRefundId = dto.ProviderRefundId ?? refund.ProviderRefundId;
            refund.ProcessedByUserId = dto.ProcessedByUserId ?? refund.ProcessedByUserId;
            refund.ProcessedAt = dto.ProcessedAt ?? (dto.Status == 2 ? DateTime.UtcNow : refund.ProcessedAt);

            await _repository.UpdateAsync(refund);

            await _auditLogService.LogAsync(
                userId: dto.ProcessedByUserId.HasValue ? (int?)dto.ProcessedByUserId.Value : null,
                action: "UpdateRefundStatus",
                entityName: "Refund",
                entityId: (int)refund.RefundId,
                oldValues: oldValues,
                newValues: JsonSerializer.Serialize(dto)
            );

            return true;
        }

        private static RefundDto MapToDto(Refund refund) => new()
        {
            RefundId = refund.RefundId,
            PaymentId = refund.PaymentId,
            Amount = refund.Amount,
            Status = refund.Status,
            Reason = refund.Reason,
            ProviderRefundId = refund.ProviderRefundId,
            CreatedAt = refund.CreatedAt,
            ProcessedAt = refund.ProcessedAt,
            ProcessedByUserId = refund.ProcessedByUserId
        };
    }
}