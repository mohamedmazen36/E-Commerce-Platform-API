using ECommercePlatform.Business.DTOs.NewFoldeProductCategoriesr;
using ECommercePlatform.Business.Services.Interfaces;
using ECommercePlatform.DataAccess.Entities;
using ECommercePlatform.DataAccess.Repositories.Interfaces;
using System.Text.Json;

namespace ECommercePlatform.Business.Services.Implementations
{
    public class ProductCategoryService : IProductCategoryService
    {
        private readonly IProductCategoryRepository _repository;
        private readonly IAuditLogService _auditLogService;

        public ProductCategoryService(
            IProductCategoryRepository repository,
            IAuditLogService auditLogService)
        {
            _repository = repository;
            _auditLogService = auditLogService;
        }

        public async Task<List<ProductCategoryResponseDto>> GetAllAsync()
        {
            var productCategories =
                await _repository.GetAllAsync();

            return productCategories
                .Select(x => new ProductCategoryResponseDto
                {
                    ProductId = x.ProductId,
                    CategoryId = x.CategoryId,
                    IsPrimary = x.IsPrimary
                })
                .ToList();
        }

        public async Task<ProductCategoryResponseDto?> GetByIdAsync(
            long productId,
            int categoryId)
        {
            var productCategory =
                await _repository.GetByIdAsync(
                    productId,
                    categoryId);

            if (productCategory == null)
                return null;

            return new ProductCategoryResponseDto
            {
                ProductId = productCategory.ProductId,
                CategoryId = productCategory.CategoryId,
                IsPrimary = productCategory.IsPrimary
            };
        }

        public async Task<ProductCategoryResponseDto> CreateAsync(
            CreateProductCategoryDto dto)
        {
            var exists = await _repository.ExistsAsync(
                dto.ProductId,
                dto.CategoryId);

            if (exists)
            {
                throw new InvalidOperationException(
                    "This product is already assigned to this category.");
            }

            var productCategory = new ProductCategory
            {
                ProductId = dto.ProductId,
                CategoryId = dto.CategoryId,
                IsPrimary = dto.IsPrimary
            };

            await _repository.AddAsync(productCategory);

            var newValues = JsonSerializer.Serialize(new
            {
                ProductId = productCategory.ProductId,
                CategoryId = productCategory.CategoryId,
                IsPrimary = productCategory.IsPrimary
            });

            await _auditLogService.LogAsync(
                userId: null,
                action: "Create",
                entityName: "ProductCategory",
                entityId: productCategory.ProductId,
                oldValues: null,
                newValues: newValues
            );

            return new ProductCategoryResponseDto
            {
                ProductId = productCategory.ProductId,
                CategoryId = productCategory.CategoryId,
                IsPrimary = productCategory.IsPrimary
            };
        }

        public async Task<bool> UpdateAsync(
            long productId,
            int categoryId,
            UpdateProductCategoryDto dto)
        {
            var productCategory =
                await _repository.GetByIdAsync(
                    productId,
                    categoryId);

            if (productCategory == null)
                return false;

            var oldValues = JsonSerializer.Serialize(new
            {
                ProductId = productCategory.ProductId,
                CategoryId = productCategory.CategoryId,
                IsPrimary = productCategory.IsPrimary
            });

            productCategory.IsPrimary = dto.IsPrimary;

            await _repository.UpdateAsync(productCategory);

            var newValues = JsonSerializer.Serialize(new
            {
                ProductId = productCategory.ProductId,
                CategoryId = productCategory.CategoryId,
                IsPrimary = productCategory.IsPrimary
            });

            await _auditLogService.LogAsync(
                userId: null,
                action: "Update",
                entityName: "ProductCategory",
                entityId: productCategory.ProductId,
                oldValues: oldValues,
                newValues: newValues
            );

            return true;
        }

        public async Task<bool> DeleteAsync(
            long productId,
            int categoryId)
        {
            var productCategory =
                await _repository.GetByIdAsync(
                    productId,
                    categoryId);

            if (productCategory == null)
                return false;

            var oldValues = JsonSerializer.Serialize(new
            {
                ProductId = productCategory.ProductId,
                CategoryId = productCategory.CategoryId,
                IsPrimary = productCategory.IsPrimary
            });

            await _repository.DeleteAsync(productCategory);

            await _auditLogService.LogAsync(
                userId: null,
                action: "Delete",
                entityName: "ProductCategory",
                entityId: productCategory.ProductId,
                oldValues: oldValues,
                newValues: null
            );

            return true;
        }
    }
}