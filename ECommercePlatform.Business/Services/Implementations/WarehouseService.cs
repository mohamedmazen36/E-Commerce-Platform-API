using System.Text.Json;
using ECommercePlatform.Business.DTOs.Warehouses;
using ECommercePlatform.Business.Services.Interfaces;
using ECommercePlatform.DataAccess.Entities;
using ECommercePlatform.DataAccess.Repositories.Interfaces;

namespace ECommercePlatform.Business.Services.Implementations
{
    public class WarehouseService : IWarehouseService
    {
        private readonly IWarehouseRepository _warehouseRepository;
        private readonly IAuditLogService _auditLogService;

        public WarehouseService(
            IWarehouseRepository warehouseRepository,
            IAuditLogService auditLogService)
        {
            _warehouseRepository = warehouseRepository;
            _auditLogService = auditLogService;
        }

        public async Task<List<WarehouseDto>> GetAllAsync()
        {
            var warehouses = await _warehouseRepository.GetAllAsync();

            return warehouses.Select(w => new WarehouseDto
            {
                WarehouseId = w.WarehouseId,
                Name = w.Name,
                Code = w.Code,
                Country = w.Country,
                City = w.City,
                AddressLine = w.AddressLine,
                IsActive = w.IsActive,
                CreatedAt = w.CreatedAt,
                UpdatedAt = w.UpdatedAt
            }).ToList();
        }

        public async Task<WarehouseDto?> GetByIdAsync(int id)
        {
            if (id <= 0)
                return null;

            var warehouse = await _warehouseRepository.GetByIdAsync(id);
            if (warehouse == null)
                return null;

            return new WarehouseDto
            {
                WarehouseId = warehouse.WarehouseId,
                Name = warehouse.Name,
                Code = warehouse.Code,
                Country = warehouse.Country,
                City = warehouse.City,
                AddressLine = warehouse.AddressLine,
                IsActive = warehouse.IsActive,
                CreatedAt = warehouse.CreatedAt,
                UpdatedAt = warehouse.UpdatedAt
            };
        }

        public async Task<WarehouseDto?> GetByCodeAsync(string code)
        {
            if (string.IsNullOrWhiteSpace(code))
                return null;

            var warehouse = await _warehouseRepository.GetByCodeAsync(code);
            if (warehouse == null)
                return null;

            return new WarehouseDto
            {
                WarehouseId = warehouse.WarehouseId,
                Name = warehouse.Name,
                Code = warehouse.Code,
                Country = warehouse.Country,
                City = warehouse.City,
                AddressLine = warehouse.AddressLine,
                IsActive = warehouse.IsActive,
                CreatedAt = warehouse.CreatedAt,
                UpdatedAt = warehouse.UpdatedAt
            };
        }

        public async Task<WarehouseDto?> AddAsync(WarehouseRequestDto dto)
        {
            if (dto == null)
                return null;

            var existingWarehouse = await _warehouseRepository.GetByCodeAsync(dto.Code);
            if (existingWarehouse != null)
                return null;

            var warehouse = new Warehouse
            {
                Name = dto.Name,
                Code = dto.Code,
                Country = dto.Country,
                City = dto.City,
                AddressLine = dto.AddressLine,
                IsActive = dto.IsActive,
                CreatedAt = DateTime.UtcNow
            };

            await _warehouseRepository.AddAsync(warehouse);

            await _auditLogService.LogAsync(
                userId: null,
                action: "CreateWarehouse",
                entityName: "Warehouse",
                entityId: warehouse.WarehouseId,
                oldValues: null,
                newValues: JsonSerializer.Serialize(dto)
            );

            return new WarehouseDto
            {
                WarehouseId = warehouse.WarehouseId,
                Name = warehouse.Name,
                Code = warehouse.Code,
                Country = warehouse.Country,
                City = warehouse.City,
                AddressLine = warehouse.AddressLine,
                IsActive = warehouse.IsActive,
                CreatedAt = warehouse.CreatedAt,
                UpdatedAt = warehouse.UpdatedAt
            };
        }

        public async Task<bool> UpdateAsync(int id, WarehouseRequestDto dto)
        {
            if (id <= 0 || dto == null)
                return false;

            var warehouse = await _warehouseRepository.GetByIdAsync(id);
            if (warehouse == null)
                return false;

            var existingCode = await _warehouseRepository.GetByCodeAsync(dto.Code);
            if (existingCode != null && existingCode.WarehouseId != id)
                return false;

            var oldValues = JsonSerializer.Serialize(new
            {
                warehouse.Name,
                warehouse.Code,
                warehouse.Country,
                warehouse.City,
                warehouse.AddressLine,
                warehouse.IsActive
            });

            warehouse.Name = dto.Name;
            warehouse.Code = dto.Code;
            warehouse.Country = dto.Country;
            warehouse.City = dto.City;
            warehouse.AddressLine = dto.AddressLine;
            warehouse.IsActive = dto.IsActive;
            warehouse.UpdatedAt = DateTime.UtcNow;

            await _warehouseRepository.UpdateAsync(warehouse);

            await _auditLogService.LogAsync(
                userId: null,
                action: "UpdateWarehouse",
                entityName: "Warehouse",
                entityId: warehouse.WarehouseId,
                oldValues: oldValues,
                newValues: JsonSerializer.Serialize(dto)
            );

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            if (id <= 0)
                return false;

            var warehouse = await _warehouseRepository.GetByIdAsync(id);
            if (warehouse == null)
                return false;

            var oldValues = JsonSerializer.Serialize(new
            {
                warehouse.Name,
                warehouse.Code,
                warehouse.Country,
                warehouse.City,
                warehouse.AddressLine,
                warehouse.IsActive
            });

            var success = await _warehouseRepository.DeleteAsync(warehouse);
            if (!success)
                return false;

            await _auditLogService.LogAsync(
                userId: null,
                action: "DeleteWarehouse",
                entityName: "Warehouse",
                entityId: id,
                oldValues: oldValues,
                newValues: null
            );

            return true;
        }
    }
}