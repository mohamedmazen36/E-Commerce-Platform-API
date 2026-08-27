using System.Text.Json;
using ECommercePlatform.Business.DTOs.Inventory;
using ECommercePlatform.Business.Services.Interfaces;
using ECommercePlatform.DataAccess.Entities;
using ECommercePlatform.DataAccess.Repositories.Interfaces;

namespace ECommercePlatform.Business.Services.Implementations
{
    public class InventoryService : IInventoryService
    {
        private readonly IInventoryRepository _repository;
        private readonly IAuditLogService _auditLogService;

        public InventoryService(
            IInventoryRepository repository,
            IAuditLogService auditLogService)
        {
            _repository = repository;
            _auditLogService = auditLogService;
        }

        public async Task<InventoryDto?> GetByIdAsync(long id)
        {
            if (id <= 0)
                return null;

            var inventory = await _repository.GetByIdAsync(id);
            if (inventory == null)
                return null;

            return MapToDto(inventory);
        }

        public async Task<InventoryDto?> GetByVariantAndWarehouseAsync(long productVariantId, int warehouseId)
        {
            if (productVariantId <= 0 || warehouseId <= 0)
                return null;

            var inventory = await _repository.GetByVariantAndWarehouseAsync(productVariantId, warehouseId);
            if (inventory == null)
                return null;

            return MapToDto(inventory);
        }

        public async Task<List<InventoryDto>> GetByVariantIdAsync(long productVariantId)
        {
            if (productVariantId <= 0)
                return new List<InventoryDto>();

            var items = await _repository.GetByVariantIdAsync(productVariantId);
            return items.Select(MapToDto).ToList();
        }

        public async Task<InventoryDto?> AddAsync(InventoryRequestDto dto)
        {
            if (dto == null || dto.ProductVariantId <= 0 || dto.WarehouseId <= 0)
                return null;

            // CK_Inventory_Quantities: QuantityOnHand >= 0, QuantityReserved >= 0, QuantityReserved <= QuantityOnHand
            if (dto.QuantityOnHand < 0 || dto.QuantityReserved < 0 || dto.QuantityReserved > dto.QuantityOnHand)
                return null;

            // CK_Inventory_ReorderLevel: ReorderLevel >= 0
            if (dto.ReorderLevel < 0)
                return null;

            // UQ_Inventory_Variant_Warehouse: يمنع تكرار نفس المتغير داخل نفس المخزن
            var existingInventory = await _repository.GetByVariantAndWarehouseAsync(dto.ProductVariantId, dto.WarehouseId);
            if (existingInventory != null)
                return null;

            var inventory = new Inventory
            {
                ProductVariantId = dto.ProductVariantId,
                WarehouseId = dto.WarehouseId,
                QuantityOnHand = dto.QuantityOnHand,
                QuantityReserved = dto.QuantityReserved,
                ReorderLevel = dto.ReorderLevel,
                UpdatedAt = DateTime.UtcNow
            };

            await _repository.AddAsync(inventory);

            await _auditLogService.LogAsync(
                userId: null,
                action: "CreateInventory",
                entityName: "Inventory",
                entityId: (int)inventory.InventoryId,
                oldValues: null,
                newValues: JsonSerializer.Serialize(dto)
            );

            return MapToDto(inventory);
        }

        public async Task<bool> UpdateAsync(long id, InventoryRequestDto dto)
        {
            if (id <= 0 || dto == null || dto.ProductVariantId <= 0 || dto.WarehouseId <= 0)
                return false;

            if (dto.QuantityOnHand < 0 || dto.QuantityReserved < 0 || dto.QuantityReserved > dto.QuantityOnHand)
                return false;

            if (dto.ReorderLevel < 0)
                return false;

            var inventory = await _repository.GetByIdAsync(id);
            if (inventory == null)
                return false;

            var existingInventory = await _repository.GetByVariantAndWarehouseAsync(dto.ProductVariantId, dto.WarehouseId);
            if (existingInventory != null && existingInventory.InventoryId != id)
                return false;

            var oldValues = JsonSerializer.Serialize(new
            {
                inventory.ProductVariantId,
                inventory.WarehouseId,
                inventory.QuantityOnHand,
                inventory.QuantityReserved,
                inventory.ReorderLevel
            });

            inventory.ProductVariantId = dto.ProductVariantId;
            inventory.WarehouseId = dto.WarehouseId;
            inventory.QuantityOnHand = dto.QuantityOnHand;
            inventory.QuantityReserved = dto.QuantityReserved;
            inventory.ReorderLevel = dto.ReorderLevel;
            inventory.UpdatedAt = DateTime.UtcNow;

            await _repository.UpdateAsync(inventory);

            await _auditLogService.LogAsync(
                userId: null,
                action: "UpdateInventory",
                entityName: "Inventory",
                entityId: (int)inventory.InventoryId,
                oldValues: oldValues,
                newValues: JsonSerializer.Serialize(dto)
            );

            return true;
        }

        public async Task<bool> DeleteAsync(long id)
        {
            if (id <= 0)
                return false;

            var inventory = await _repository.GetByIdAsync(id);
            if (inventory == null)
                return false;

            var oldValues = JsonSerializer.Serialize(new
            {
                inventory.ProductVariantId,
                inventory.WarehouseId,
                inventory.QuantityOnHand,
                inventory.QuantityReserved,
                inventory.ReorderLevel
            });

            var success = await _repository.DeleteAsync(inventory);
            if (!success)
                return false;

            await _auditLogService.LogAsync(
                userId: null,
                action: "DeleteInventory",
                entityName: "Inventory",
                entityId: (int)id,
                oldValues: oldValues,
                newValues: null
            );

            return true;
        }

        private static InventoryDto MapToDto(Inventory inventory) => new()
        {
            InventoryId = inventory.InventoryId,
            ProductVariantId = inventory.ProductVariantId,
            WarehouseId = inventory.WarehouseId,
            QuantityOnHand = inventory.QuantityOnHand,
            QuantityReserved = inventory.QuantityReserved,
            ReorderLevel = inventory.ReorderLevel,
            UpdatedAt = inventory.UpdatedAt
        };
    }
}