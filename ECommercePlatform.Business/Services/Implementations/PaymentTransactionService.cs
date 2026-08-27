using System.Text.Json;
using ECommercePlatform.Business.DTOs.PaymentTransactions;
using ECommercePlatform.Business.Services.Interfaces;
using ECommercePlatform.DataAccess.Entities;
using ECommercePlatform.DataAccess.Repositories.Interfaces;

namespace ECommercePlatform.Business.Services.Implementations
{
    public class PaymentTransactionService : IPaymentTransactionService
    {
        private readonly IPaymentTransactionRepository _repository;
        private readonly IPaymentRepository _paymentRepository;
        private readonly IAuditLogService _auditLogService;

        public PaymentTransactionService(
            IPaymentTransactionRepository repository,
            IPaymentRepository paymentRepository,
            IAuditLogService auditLogService)
        {
            _repository = repository;
            _paymentRepository = paymentRepository;
            _auditLogService = auditLogService;
        }

        public async Task<List<PaymentTransactionDto>> GetAllAsync()
        {
            var items = await _repository.GetAllAsync();
            return items.Select(MapToDto).ToList();
        }

        public async Task<PaymentTransactionDto?> GetByIdAsync(long id)
        {
            if (id <= 0)
                return null;

            var transaction = await _repository.GetByIdAsync(id);
            if (transaction == null)
                return null;

            return MapToDto(transaction);
        }

        public async Task<List<PaymentTransactionDto>> GetByPaymentIdAsync(long paymentId)
        {
            if (paymentId <= 0)
                return new List<PaymentTransactionDto>();

            var items = await _repository.GetByPaymentIdAsync(paymentId);
            return items.Select(MapToDto).ToList();
        }

        public async Task<PaymentTransactionDto?> AddAsync(CreatePaymentTransactionDto dto)
        {
            if (dto == null || dto.PaymentId <= 0)
                return null;

            // CK_PaymentTransactions_Amount: Amount > 0
            if (dto.Amount <= 0)
                return null;

            var payment = await _paymentRepository.GetByIdAsync(dto.PaymentId);
            if (payment == null)
                return null;

            var transaction = new PaymentTransaction
            {
                PaymentId = dto.PaymentId,
                TransactionType = dto.TransactionType,
                Status = dto.Status,
                Amount = dto.Amount,
                ProviderTransactionId = dto.ProviderTransactionId,
                FailureReason = dto.FailureReason,
                CreatedAt = DateTime.UtcNow
            };

            await _repository.AddAsync(transaction);

            await _auditLogService.LogAsync(
                userId: null,
                action: "CreatePaymentTransaction",
                entityName: "PaymentTransaction",
                entityId: (int)transaction.PaymentTransactionId,
                oldValues: null,
                newValues: JsonSerializer.Serialize(dto)
            );

            return MapToDto(transaction);
        }

        private static PaymentTransactionDto MapToDto(PaymentTransaction transaction) => new()
        {
            PaymentTransactionId = transaction.PaymentTransactionId,
            PaymentId = transaction.PaymentId,
            TransactionType = transaction.TransactionType,
            Status = transaction.Status,
            Amount = transaction.Amount,
            ProviderTransactionId = transaction.ProviderTransactionId,
            FailureReason = transaction.FailureReason,
            CreatedAt = transaction.CreatedAt
        };
    }
}