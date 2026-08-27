using ECommercePlatform.Business.DTOs.Categories;
using ECommercePlatform.Business.Services.Interfaces;
using ECommercePlatform.DataAccess.Entities;
using ECommercePlatform.DataAccess.Repositories.Interfaces;
using System.Text.Json;

namespace ECommercePlatform.Business.Services.Implementations
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _repository;
        private readonly IAuditLogService _auditLogService;

        public CategoryService(
            ICategoryRepository repository,
            IAuditLogService auditLogService)
        {
            _repository = repository;
            _auditLogService = auditLogService;
        }

        public async Task<List<CategoryResponseDto>> GetAllAsync()
        {
            var categories = await _repository.GetAllAsync();

            return categories
                .Select(x => new CategoryResponseDto
                {
                    CategoryId = x.CategoryId,
                    ParentCategoryId = x.ParentCategoryId,
                    Name = x.Name,
                    Slug = x.Slug,
                    Description = x.Description,
                    IsActive = x.IsActive,
                    CreatedAt = x.CreatedAt,
                    UpdatedAt = x.UpdatedAt
                })
                .ToList();
        }

        public async Task<CategoryResponseDto?> GetByIdAsync(int id)
        {
            var category = await _repository.GetByIdAsync(id);

            if (category == null)
                return null;

            return new CategoryResponseDto
            {
                CategoryId = category.CategoryId,
                ParentCategoryId = category.ParentCategoryId,
                Name = category.Name,
                Slug = category.Slug,
                Description = category.Description,
                IsActive = category.IsActive,
                CreatedAt = category.CreatedAt,
                UpdatedAt = category.UpdatedAt
            };
        }

        public async Task<CategoryResponseDto> CreateAsync(
            CreateCategoryDto dto)
        {
            if (dto.ParentCategoryId.HasValue)
            {
                var parentExists = await _repository.ExistsAsync(
                    dto.ParentCategoryId.Value);

                if (!parentExists)
                {
                    throw new KeyNotFoundException(
                        "Parent category not found.");
                }
            }

            var slugExists = await _repository.ExistsBySlugAsync(
                dto.Slug);

            if (slugExists)
            {
                throw new InvalidOperationException(
                    "Category slug already exists.");
            }

            var category = new Category
            {
                ParentCategoryId = dto.ParentCategoryId,
                Name = dto.Name,
                Slug = dto.Slug,
                Description = dto.Description,
                IsActive = dto.IsActive,
                CreatedAt = DateTime.UtcNow
            };

            await _repository.AddAsync(category);

            var newValues = JsonSerializer.Serialize(new
            {
                category.CategoryId,
                category.ParentCategoryId,
                category.Name,
                category.Slug,
                category.Description,
                category.IsActive
            });

            await _auditLogService.LogAsync(
                userId: null,
                action: "Create",
                entityName: "Category",
                entityId: category.CategoryId,
                oldValues: null,
                newValues: newValues
            );

            return new CategoryResponseDto
            {
                CategoryId = category.CategoryId,
                ParentCategoryId = category.ParentCategoryId,
                Name = category.Name,
                Slug = category.Slug,
                Description = category.Description,
                IsActive = category.IsActive,
                CreatedAt = category.CreatedAt,
                UpdatedAt = category.UpdatedAt
            };
        }

        public async Task<bool> UpdateAsync(
            int id,
            UpdateCategoryDto dto)
        {
            var category = await _repository.GetByIdAsync(id);

            if (category == null)
                return false;

            if (dto.ParentCategoryId.HasValue)
            {
                if (dto.ParentCategoryId.Value == id)
                {
                    throw new InvalidOperationException(
                        "A category cannot be its own parent.");
                }

                var parentExists = await _repository.ExistsAsync(
                    dto.ParentCategoryId.Value);

                if (!parentExists)
                {
                    throw new KeyNotFoundException(
                        "Parent category not found.");
                }
            }

            var slugExists = await _repository.ExistsBySlugAsync(
                dto.Slug,
                id);

            if (slugExists)
            {
                throw new InvalidOperationException(
                    "Category slug already exists.");
            }

            var oldValues = JsonSerializer.Serialize(new
            {
                category.CategoryId,
                category.ParentCategoryId,
                category.Name,
                category.Slug,
                category.Description,
                category.IsActive,
                category.CreatedAt,
                category.UpdatedAt
            });

            category.ParentCategoryId = dto.ParentCategoryId;
            category.Name = dto.Name;
            category.Slug = dto.Slug;
            category.Description = dto.Description;
            category.IsActive = dto.IsActive;
            category.UpdatedAt = DateTime.UtcNow;

            await _repository.UpdateAsync(category);

            var newValues = JsonSerializer.Serialize(new
            {
                category.CategoryId,
                category.ParentCategoryId,
                category.Name,
                category.Slug,
                category.Description,
                category.IsActive,
                category.CreatedAt,
                category.UpdatedAt
            });

            await _auditLogService.LogAsync(
                userId: null,
                action: "Update",
                entityName: "Category",
                entityId: category.CategoryId,
                oldValues: oldValues,
                newValues: newValues
            );

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var category = await _repository.GetByIdAsync(id);

            if (category == null)
                return false;

            if (category.InverseParentCategory.Any())
            {
                throw new InvalidOperationException(
                    "Cannot delete a category that has child categories.");
            }

            if (category.ProductCategories.Any())
            {
                throw new InvalidOperationException(
                    "Cannot delete a category assigned to products.");
            }

            var oldValues = JsonSerializer.Serialize(new
            {
                category.CategoryId,
                category.ParentCategoryId,
                category.Name,
                category.Slug,
                category.Description,
                category.IsActive,
                category.CreatedAt,
                category.UpdatedAt
            });

            await _repository.DeleteAsync(category);

            await _auditLogService.LogAsync(
                userId: null,
                action: "Delete",
                entityName: "Category",
                entityId: category.CategoryId,
                oldValues: oldValues,
                newValues: null
            );

            return true;
        }
    }
}