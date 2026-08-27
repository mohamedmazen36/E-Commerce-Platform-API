using System.Text.Json;
using ECommercePlatform.Business.DTOs.InventoryTransactions;
using ECommercePlatform.Business.Services.Interfaces;
using ECommercePlatform.DataAccess.Entities;
using ECommercePlatform.DataAccess.Repositories.Interfaces;

namespace ECommercePlatform.Business.Services.Implementations
{
    public class InventoryTransactionService : IInventoryTransactionService
    {
        private readonly IInventoryTransactionRepository _repository;
        private readonly IInventoryRepository _inventoryRepository;
        private readonly IAuditLogService _auditLogService;

        public InventoryTransactionService(
            IInventoryTransactionRepository repository,
            IInventoryRepository inventoryRepository,
            IAuditLogService auditLogService)
        {
            _repository = repository;
            _inventoryRepository = inventoryRepository;
            _auditLogService = auditLogService;
        }

        public async Task<List<InventoryTransactionDto>> GetAllAsync(int pageNumber = 1, int pageSize = 10)
        {
            var items = await _repository.GetAllAsync(pageNumber, pageSize);
            return items.Select(MapToDto).ToList();
        }

        public async Task<InventoryTransactionDto?> GetByIdAsync(long id)
        {
            if (id <= 0)
                return null;

            var transaction = await _repository.GetByIdAsync(id);
            if (transaction == null)
                return null;

            return MapToDto(transaction);
        }

        public async Task<List<InventoryTransactionDto>> GetByInventoryIdAsync(long inventoryId, int pageNumber = 1, int pageSize = 10)
        {
            if (inventoryId <= 0)
                return new List<InventoryTransactionDto>();

            var items = await _repository.GetByInventoryIdAsync(inventoryId, pageNumber, pageSize);
            return items.Select(MapToDto).ToList();
        }

        public async Task<InventoryTransactionDto?> AddAsync(InventoryTransactionRequestDto dto)
        {
            if (dto == null || dto.InventoryId <= 0)
                return null;

            // CK_InventoryTransactions_Quantity: Quantity != 0
            if (dto.Quantity == 0)
                return null;

            var inventory = await _inventoryRepository.GetByIdAsync(dto.InventoryId);
            if (inventory == null)
                return null;

            var transaction = new InventoryTransaction
            {
                InventoryId = dto.InventoryId,
                TransactionType = dto.TransactionType,
                Quantity = dto.Quantity,
                ReferenceType = dto.ReferenceType,
                ReferenceId = dto.ReferenceId,
                Notes = dto.Notes,
                CreatedByUserId = dto.CreatedByUserId,
                CreatedAt = DateTime.UtcNow
            };

            await _repository.AddAsync(transaction);

            await _auditLogService.LogAsync(
                userId: (int?)dto.CreatedByUserId,
                action: "CreateInventoryTransaction",
                entityName: "InventoryTransaction",
                entityId: (int)transaction.InventoryTransactionId,
                oldValues: null,
                newValues: JsonSerializer.Serialize(dto)
            );

            return MapToDto(transaction);
        }

        private static InventoryTransactionDto MapToDto(InventoryTransaction transaction) => new()
        {
            InventoryTransactionId = transaction.InventoryTransactionId,
            InventoryId = transaction.InventoryId,
            TransactionType = transaction.TransactionType,
            Quantity = transaction.Quantity,
            ReferenceType = transaction.ReferenceType,
            ReferenceId = transaction.ReferenceId,
            Notes = transaction.Notes,
            CreatedByUserId = transaction.CreatedByUserId,
            CreatedAt = transaction.CreatedAt
        };
    }
}