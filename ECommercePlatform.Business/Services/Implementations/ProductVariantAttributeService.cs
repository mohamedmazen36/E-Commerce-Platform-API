using ECommercePlatform.Business.DTOs.ProductVariantAttribute;
using ECommercePlatform.Business.Services.Interfaces;
using ECommercePlatform.DataAccess.Entities;
using ECommercePlatform.DataAccess.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace ECommercePlatform.Business.Services.Implementations
{
    public class ProductVariantAttributeService : IProductVariantAttributeService
    {
        private readonly IProductVariantAttributeRepository _repository;
        private readonly IAuditLogService _auditLogService;

        public ProductVariantAttributeService(
            IProductVariantAttributeRepository repository,
            IAuditLogService auditLogService)
        {
            _repository = repository;
            _auditLogService = auditLogService;
        }

        public async Task<List<ProductVariantAttributeDto>> GetByVariantIdAsync(long variantId)
        {
            if (variantId <= 0)
                return new List<ProductVariantAttributeDto>();

            var items = await _repository.GetByVariantIdAsync(variantId);

            return items.Select(x => new ProductVariantAttributeDto
            {
                ProductVariantId = x.ProductVariantId,
                AttributeValueId = x.AttributeValueId,
                AttributeName = x.AttributeValue?.Attribute?.Name,
                Value = x.AttributeValue?.Value
            }).ToList();
        }

        public async Task<ProductVariantAttributeDto> CreateAsync(
            ProductVariantAttributeRequestDto dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            var entity = new ProductVariantAttribute
            {
                ProductVariantId = dto.ProductVariantId,
                AttributeValueId = dto.AttributeValueId
            };

            await _repository.AddAsync(entity);

            // Audit Log: Create
            await _auditLogService.LogAsync(
                userId: null,
                action: "Create",
                entityName: "ProductVariantAttribute",
                entityId: dto.ProductVariantId,
                oldValues: null,
                newValues: JsonSerializer.Serialize(new
                {
                    dto.ProductVariantId,
                    dto.AttributeValueId
                })
            );

            return new ProductVariantAttributeDto
            {
                ProductVariantId = entity.ProductVariantId,
                AttributeValueId = entity.AttributeValueId
            };
        }

        public async Task<bool> DeleteAsync(
            long variantId,
            int attributeValueId)
        {
            if (variantId <= 0 || attributeValueId <= 0)
                return false;

            var oldValues = JsonSerializer.Serialize(new
            {
                ProductVariantId = variantId,
                AttributeValueId = attributeValueId
            });

            var deleted = await _repository.DeleteAsync(
                variantId,
                attributeValueId);

            if (!deleted)
                return false;

            // Audit Log: Delete
            await _auditLogService.LogAsync(
                userId: null,
                action: "Delete",
                entityName: "ProductVariantAttribute",
                entityId: variantId,
                oldValues: oldValues,
                newValues: null
            );

            return true;
        }
    }
}