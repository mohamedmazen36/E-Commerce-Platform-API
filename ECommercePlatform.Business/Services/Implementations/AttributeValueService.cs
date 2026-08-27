using System.Text.Json;
using ECommercePlatform.Business.DTOs.AttributeValues;
using ECommercePlatform.Business.Services.Interfaces;
using ECommercePlatform.DataAccess.Entities;
using ECommercePlatform.DataAccess.Repositories.Interfaces;

namespace ECommercePlatform.Business.Services.Implementations
{
    public class AttributeValueService : IAttributeValueService
    {
        private readonly IAttributeValueRepository _attributeValueRepository;
        private readonly IAuditLogService _auditLogService;

        public AttributeValueService(
            IAttributeValueRepository attributeValueRepository,
            IAuditLogService auditLogService)
        {
            _attributeValueRepository = attributeValueRepository;
            _auditLogService = auditLogService;
        }

        public async Task<List<AttributeValueDto>> GetAllAsync()
        {
            var values = await _attributeValueRepository.GetAllAsync();
            return values.Select(MapToDto).ToList();
        }

        public async Task<List<AttributeValueDto>> GetByAttributeIdAsync(int attributeId)
        {
            var values = await _attributeValueRepository.GetByAttributeIdAsync(attributeId);
            return values.Select(MapToDto).ToList();
        }

        public async Task<AttributeValueDto?> GetByIdAsync(int attributeValueId)
        {
            var value = await _attributeValueRepository.GetByIdAsync(attributeValueId);
            return value == null ? null : MapToDto(value);
        }

        public async Task<AttributeValueDto> CreateAsync(CreateAttributeValueDto dto, long currentUserId)
        {
            if (await _attributeValueRepository.ExistsAsync(dto.AttributeId, dto.Value))
            {
                throw new InvalidOperationException($"Value '{dto.Value}' already exists for this attribute.");
            }

            var entity = new AttributeValue
            {
                AttributeId = dto.AttributeId,
                Value = dto.Value
            };

            await _attributeValueRepository.AddAsync(entity);

            await _auditLogService.LogAsync(
                userId: currentUserId,
                action: "CreateAttributeValue",
                entityName: "AttributeValue",
                entityId: entity.AttributeValueId,
                oldValues: null,
                newValues: JsonSerializer.Serialize(dto)
            );

            var createdEntity = await _attributeValueRepository.GetByIdAsync(entity.AttributeValueId);
            return MapToDto(createdEntity ?? entity);
        }

        public async Task<AttributeValueDto?> UpdateAsync(int attributeValueId, CreateAttributeValueDto dto, long currentUserId)
        {
            var entity = await _attributeValueRepository.GetByIdAsync(attributeValueId);
            if (entity == null) return null;

            if (!entity.Value.Equals(dto.Value, StringComparison.OrdinalIgnoreCase) &&
                await _attributeValueRepository.ExistsAsync(dto.AttributeId, dto.Value))
            {
                throw new InvalidOperationException($"Value '{dto.Value}' already exists for this attribute.");
            }

            var oldValues = JsonSerializer.Serialize(MapToDto(entity));

            entity.AttributeId = dto.AttributeId;
            entity.Value = dto.Value;

            await _attributeValueRepository.UpdateAsync(entity);

            await _auditLogService.LogAsync(
                userId: currentUserId,
                action: "UpdateAttributeValue",
                entityName: "AttributeValue",
                entityId: entity.AttributeValueId,
                oldValues: oldValues,
                newValues: JsonSerializer.Serialize(dto)
            );

            return MapToDto(entity);
        }

        public async Task<bool> DeleteAsync(int attributeValueId, long currentUserId)
        {
            var entity = await _attributeValueRepository.GetByIdAsync(attributeValueId);
            if (entity == null) return false;

            var oldValues = JsonSerializer.Serialize(MapToDto(entity));

            await _attributeValueRepository.DeleteAsync(attributeValueId);

            await _auditLogService.LogAsync(
                userId: currentUserId,
                action: "DeleteAttributeValue",
                entityName: "AttributeValue",
                entityId: attributeValueId,
                oldValues: oldValues,
                newValues: null
            );

            return true;
        }

        private static AttributeValueDto MapToDto(AttributeValue entity)
        {
            return new AttributeValueDto
            {
                AttributeValueId = entity.AttributeValueId,
                AttributeId = entity.AttributeId,
                AttributeName = entity.Attribute?.Name ?? string.Empty,
                Value = entity.Value
            };
        }
    }
}