using System.Text.Json;
using ECommercePlatform.Business.DTOs.ProductVariants;
using ECommercePlatform.Business.Services.Interfaces;
using ECommercePlatform.DataAccess.Entities;
using ECommercePlatform.DataAccess.Repositories.Interfaces;

namespace ECommercePlatform.Business.Services.Implementations
{
    public class ProductVariantService : IProductVariantService
    {
        private readonly IProductVariantRepository _variantRepository;
        private readonly IAuditLogService _auditLogService;

        public ProductVariantService(
            IProductVariantRepository variantRepository,
            IAuditLogService auditLogService)
        {
            _variantRepository = variantRepository;
            _auditLogService = auditLogService;
        }

        public async Task<List<ProductVariantDto>> GetAllAsync()
        {
            var variants = await _variantRepository.GetAllAsync();

            return variants.Select(v => new ProductVariantDto
            {
                ProductVariantId = v.ProductVariantId,
                ProductId = v.ProductId,
                SKU = v.Sku,
                Barcode = v.Barcode,
                Price = v.Price,
                CompareAtPrice = v.CompareAtPrice,
                Weight = v.Weight,
                IsActive = v.IsActive,
                CreatedAt = v.CreatedAt,
                UpdatedAt = v.UpdatedAt
            }).ToList();
        }

        public async Task<ProductVariantDto?> GetByIdAsync(long id)
        {
            if (id <= 0)
                return null;

            var variant = await _variantRepository.GetByIdAsync(id);
            if (variant == null)
                return null;

            return new ProductVariantDto
            {
                ProductVariantId = variant.ProductVariantId,
                ProductId = variant.ProductId,
                SKU = variant.Sku,
                Barcode = variant.Barcode,
                Price = variant.Price,
                CompareAtPrice = variant.CompareAtPrice,
                Weight = variant.Weight,
                IsActive = variant.IsActive,
                CreatedAt = variant.CreatedAt,
                UpdatedAt = variant.UpdatedAt
            };
        }

        public async Task<List<ProductVariantDto>> GetByProductIdAsync(long productId)
        {
            if (productId <= 0)
                return new List<ProductVariantDto>();

            var variants = await _variantRepository.GetByProductIdAsync(productId);

            return variants.Select(v => new ProductVariantDto
            {
                ProductVariantId = v.ProductVariantId,
                ProductId = v.ProductId,
                SKU = v.Sku,
                Barcode = v.Barcode,
                Price = v.Price,
                CompareAtPrice = v.CompareAtPrice,
                Weight = v.Weight,
                IsActive = v.IsActive,
                CreatedAt = v.CreatedAt,
                UpdatedAt = v.UpdatedAt
            }).ToList();
        }

        public async Task<ProductVariantDto?> AddAsync(ProductVariantRequestDto dto)
        {
            if (dto == null || dto.ProductId <= 0 || string.IsNullOrWhiteSpace(dto.SKU))
                return null;

            // CK_ProductVariants_Price
            if (dto.Price < 0)
                return null;

            // CK_ProductVariants_CompareAtPrice
            if (dto.CompareAtPrice.HasValue && dto.CompareAtPrice < dto.Price)
                return null;

            // CK_ProductVariants_Weight
            if (dto.Weight.HasValue && dto.Weight <= 0)
                return null;

            // UQ_ProductVariants_SKU
            var existingSku = await _variantRepository.GetBySkuAsync(dto.SKU.Trim());
            if (existingSku != null)
                return null;

            var variant = new ProductVariant
            {
                ProductId = dto.ProductId,
                Sku = dto.SKU.Trim(),
                Barcode = dto.Barcode?.Trim(),
                Price = dto.Price,
                CompareAtPrice = dto.CompareAtPrice,
                Weight = dto.Weight,
                IsActive = dto.IsActive,
                CreatedAt = DateTime.UtcNow
            };

            await _variantRepository.AddAsync(variant);

            await _auditLogService.LogAsync(
                userId: null,
                action: "CreateProductVariant",
                entityName: "ProductVariant",
                entityId: (int)variant.ProductVariantId,
                oldValues: null,
                newValues: JsonSerializer.Serialize(dto)
            );

            return new ProductVariantDto
            {
                ProductVariantId = variant.ProductVariantId,
                ProductId = variant.ProductId,
                SKU = variant.Sku,
                Barcode = variant.Barcode,
                Price = variant.Price,
                CompareAtPrice = variant.CompareAtPrice,
                Weight = variant.Weight,
                IsActive = variant.IsActive,
                CreatedAt = variant.CreatedAt,
                UpdatedAt = variant.UpdatedAt
            };
        }

        public async Task<bool> UpdateAsync(long id, ProductVariantRequestDto dto)
        {
            if (id <= 0 || dto == null || dto.ProductId <= 0 || string.IsNullOrWhiteSpace(dto.SKU))
                return false;

            if (dto.Price < 0)
                return false;

            if (dto.CompareAtPrice.HasValue && dto.CompareAtPrice < dto.Price)
                return false;

            if (dto.Weight.HasValue && dto.Weight <= 0)
                return false;

            var variant = await _variantRepository.GetByIdAsync(id);
            if (variant == null)
                return false;

            var existingSku = await _variantRepository.GetBySkuAsync(dto.SKU.Trim());
            if (existingSku != null && existingSku.ProductVariantId != id)
                return false;

            var oldValues = JsonSerializer.Serialize(new
            {
                variant.ProductId,
                variant.Sku,
                variant.Barcode,
                variant.Price,
                variant.CompareAtPrice,
                variant.Weight,
                variant.IsActive
            });

            variant.ProductId = dto.ProductId;
            variant.Sku = dto.SKU.Trim();
            variant.Barcode = dto.Barcode?.Trim();
            variant.Price = dto.Price;
            variant.CompareAtPrice = dto.CompareAtPrice;
            variant.Weight = dto.Weight;
            variant.IsActive = dto.IsActive;
            variant.UpdatedAt = DateTime.UtcNow;

            await _variantRepository.UpdateAsync(variant);

            await _auditLogService.LogAsync(
                userId: null,
                action: "UpdateProductVariant",
                entityName: "ProductVariant",
                entityId: (int)variant.ProductVariantId,
                oldValues: oldValues,
                newValues: JsonSerializer.Serialize(dto)
            );

            return true;
        }

        public async Task<bool> DeleteAsync(long id)
        {
            if (id <= 0)
                return false;

            var variant = await _variantRepository.GetByIdAsync(id);
            if (variant == null)
                return false;

            var oldValues = JsonSerializer.Serialize(new
            {
                variant.ProductId,
                variant.Sku,
                variant.Barcode,
                variant.Price,
                variant.CompareAtPrice,
                variant.Weight,
                variant.IsActive
            });

            var success = await _variantRepository.DeleteAsync(variant);
            if (!success)
                return false;

            await _auditLogService.LogAsync(
                userId: null,
                action: "DeleteProductVariant",
                entityName: "ProductVariant",
                entityId: (int)id,
                oldValues: oldValues,
                newValues: null
            );

            return true;
        }
    }
}