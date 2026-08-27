using System.Text.Json;
using ECommercePlatform.Business.DTOs.ShippingMethods;
using ECommercePlatform.Business.Services.Interfaces;
using ECommercePlatform.DataAccess.Entities;
using ECommercePlatform.DataAccess.Repositories.Interfaces;

namespace ECommercePlatform.Business.Services.Implementations
{
    public class ShippingMethodService : IShippingMethodService
    {
        private readonly IShippingMethodRepository _shippingMethodRepository;
        private readonly IAuditLogService _auditLogService;

        public ShippingMethodService(
            IShippingMethodRepository shippingMethodRepository,
            IAuditLogService auditLogService)
        {
            _shippingMethodRepository = shippingMethodRepository;
            _auditLogService = auditLogService;
        }

        public async Task<List<ShippingMethodDto>> GetAllAsync()
        {
            var methods = await _shippingMethodRepository.GetAllAsync();

            return methods.Select(m => new ShippingMethodDto
            {
                ShippingMethodId = m.ShippingMethodId,
                Name = m.Name,
                Description = m.Description,
                Cost = m.Cost,
                EstimatedMinDays = m.EstimatedMinDays,
                EstimatedMaxDays = m.EstimatedMaxDays,
                IsActive = m.IsActive,
                CreatedAt = m.CreatedAt
            }).ToList();
        }

        public async Task<ShippingMethodDto?> GetByIdAsync(int id)
        {
            if (id <= 0)
                return null;

            var method = await _shippingMethodRepository.GetByIdAsync(id);
            if (method == null)
                return null;

            return new ShippingMethodDto
            {
                ShippingMethodId = method.ShippingMethodId,
                Name = method.Name,
                Description = method.Description,
                Cost = method.Cost,
                EstimatedMinDays = method.EstimatedMinDays,
                EstimatedMaxDays = method.EstimatedMaxDays,
                IsActive = method.IsActive,
                CreatedAt = method.CreatedAt
            };
        }

        public async Task<ShippingMethodDto?> AddAsync(ShippingMethodRequestDto dto)
        {
            if (dto == null || dto.Cost < 0)
                return null;

            if (dto.EstimatedMinDays < 0 || (dto.EstimatedMaxDays.HasValue && dto.EstimatedMaxDays < dto.EstimatedMinDays))
                return null;

            var existingMethod = await _shippingMethodRepository.GetByNameAsync(dto.Name);
            if (existingMethod != null)
                return null;

            var method = new ShippingMethod
            {
                Name = dto.Name,
                Description = dto.Description,
                Cost = dto.Cost,
                EstimatedMinDays = dto.EstimatedMinDays,
                EstimatedMaxDays = dto.EstimatedMaxDays,
                IsActive = dto.IsActive,
                CreatedAt = DateTime.UtcNow
            };

            await _shippingMethodRepository.AddAsync(method);

            await _auditLogService.LogAsync(
                userId: null,
                action: "CreateShippingMethod",
                entityName: "ShippingMethod",
                entityId: method.ShippingMethodId,
                oldValues: null,
                newValues: JsonSerializer.Serialize(dto)
            );

            return new ShippingMethodDto
            {
                ShippingMethodId = method.ShippingMethodId,
                Name = method.Name,
                Description = method.Description,
                Cost = method.Cost,
                EstimatedMinDays = method.EstimatedMinDays,
                EstimatedMaxDays = method.EstimatedMaxDays,
                IsActive = method.IsActive,
                CreatedAt = method.CreatedAt
            };
        }

        public async Task<bool> UpdateAsync(int id, ShippingMethodRequestDto dto)
        {
            if (id <= 0 || dto == null || dto.Cost < 0)
                return false;

            if (dto.EstimatedMinDays < 0 || (dto.EstimatedMaxDays.HasValue && dto.EstimatedMaxDays < dto.EstimatedMinDays))
                return false;

            var method = await _shippingMethodRepository.GetByIdAsync(id);
            if (method == null)
                return false;

            var existingName = await _shippingMethodRepository.GetByNameAsync(dto.Name);
            if (existingName != null && existingName.ShippingMethodId != id)
                return false;

            var oldValues = JsonSerializer.Serialize(new
            {
                method.Name,
                method.Description,
                method.Cost,
                method.EstimatedMinDays,
                method.EstimatedMaxDays,
                method.IsActive
            });

            method.Name = dto.Name;
            method.Description = dto.Description;
            method.Cost = dto.Cost;
            method.EstimatedMinDays = dto.EstimatedMinDays;
            method.EstimatedMaxDays = dto.EstimatedMaxDays;
            method.IsActive = dto.IsActive;

            await _shippingMethodRepository.UpdateAsync(method);

            await _auditLogService.LogAsync(
                userId: null,
                action: "UpdateShippingMethod",
                entityName: "ShippingMethod",
                entityId: method.ShippingMethodId,
                oldValues: oldValues,
                newValues: JsonSerializer.Serialize(dto)
            );

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            if (id <= 0)
                return false;

            var method = await _shippingMethodRepository.GetByIdAsync(id);
            if (method == null)
                return false;

            var oldValues = JsonSerializer.Serialize(new
            {
                method.Name,
                method.Description,
                method.Cost,
                method.EstimatedMinDays,
                method.EstimatedMaxDays,
                method.IsActive
            });

            var success = await _shippingMethodRepository.DeleteAsync(method);
            if (!success)
                return false;

            await _auditLogService.LogAsync(
                userId: null,
                action: "DeleteShippingMethod",
                entityName: "ShippingMethod",
                entityId: id,
                oldValues: oldValues,
                newValues: null
            );

            return true;
        }
    }
}