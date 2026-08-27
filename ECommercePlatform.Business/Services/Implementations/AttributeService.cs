using AttributeEntity = ECommercePlatform.DataAccess.Entities.Attribute;
using System.Text.Json;
using ECommercePlatform.Business.DTOs.Attributes;
using ECommercePlatform.Business.Services.Interfaces;
using ECommercePlatform.DataAccess.Repositories.Interfaces;

namespace ECommercePlatform.Business.Services.Implementations
{
    public class AttributeService : IAttributeService
    {
        private readonly IAttributeRepository _attributeRepository;
        private readonly IAuditLogService _auditLogService;

        public AttributeService(
            IAttributeRepository attributeRepository,
            IAuditLogService auditLogService)
        {
            _attributeRepository = attributeRepository;
            _auditLogService = auditLogService;
        }

        public async Task<List<AttributeDto>> GetAllAsync()
        {
            var attributes = await _attributeRepository.GetAllAsync();
            return attributes.Select(MapToDto).ToList();
        }

        public async Task<AttributeDto?> GetByIdAsync(int attributeId)
        {
            var attribute = await _attributeRepository.GetByIdAsync(attributeId);
            return attribute == null ? null : MapToDto(attribute);
        }

        public async Task<AttributeDto> CreateAsync(CreateAttributeDto dto, long currentUserId)
        {
            if (await _attributeRepository.ExistsByNameAsync(dto.Name))
            {
                throw new InvalidOperationException($"Attribute with name '{dto.Name}' already exists.");
            }

            var attribute = new AttributeEntity { Name = dto.Name };
            await _attributeRepository.AddAsync(attribute);

            await _auditLogService.LogAsync(
                userId: currentUserId,
                action: "CreateAttribute",
                entityName: "Attribute",
                entityId: attribute.AttributeId,
                oldValues: null,
                newValues: JsonSerializer.Serialize(dto)
            );

            return MapToDto(attribute);
        }

        public async Task<AttributeDto?> UpdateAsync(int attributeId, CreateAttributeDto dto, long currentUserId)
        {
            var attribute = await _attributeRepository.GetByIdAsync(attributeId);
            if (attribute == null) return null;

            // التأكد من عدم وجود خاصية أخرى بنفس الاسم الجديد
            if (!attribute.Name.Equals(dto.Name, StringComparison.OrdinalIgnoreCase) &&
                await _attributeRepository.ExistsByNameAsync(dto.Name))
            {
                throw new InvalidOperationException($"Attribute with name '{dto.Name}' already exists.");
            }

            var oldValues = JsonSerializer.Serialize(MapToDto(attribute));

            attribute.Name = dto.Name;

            await _attributeRepository.UpdateAsync(attribute);

            await _auditLogService.LogAsync(
                userId: currentUserId,
                action: "UpdateAttribute",
                entityName: "Attribute",
                entityId: attribute.AttributeId,
                oldValues: oldValues,
                newValues: JsonSerializer.Serialize(dto)
            );

            return MapToDto(attribute);
        }

        public async Task<bool> DeleteAsync(int attributeId, long currentUserId)
        {
            var attribute = await _attributeRepository.GetByIdAsync(attributeId);
            if (attribute == null) return false;

            var oldValues = JsonSerializer.Serialize(MapToDto(attribute));

            await _attributeRepository.DeleteAsync(attributeId);

            await _auditLogService.LogAsync(
                userId: currentUserId,
                action: "DeleteAttribute",
                entityName: "Attribute",
                entityId: attributeId,
                oldValues: oldValues,
                newValues: null
            );

            return true;
        }

        private static AttributeDto MapToDto(AttributeEntity attribute)
        {
            return new AttributeDto
            {
                AttributeId = attribute.AttributeId,
                Name = attribute.Name
            };
        }
    }
}