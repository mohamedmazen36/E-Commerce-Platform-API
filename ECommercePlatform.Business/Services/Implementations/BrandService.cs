using ECommercePlatform.Business.DTOs.Brands;
using ECommercePlatform.Business.Services.Interfaces;
using ECommercePlatform.DataAccess.Entities;
using ECommercePlatform.DataAccess.Repositories.Interfaces;

namespace ECommercePlatform.Business.Services.Implementations
{
    public class BrandService : IBrandService
    {
        private readonly IBrandRepository _brandRepository;
        private readonly IAuditLogRepository _auditLogRepository;

        public BrandService(IBrandRepository brandRepository, IAuditLogRepository auditLogRepository)
        {
            _brandRepository = brandRepository;
            _auditLogRepository = auditLogRepository;
        }

        public async Task<List<BrandDto>> GetAllAsync()
        {
            var brands = await _brandRepository.GetAllAsync();
            return brands.Select(MapToDto).ToList();
        }

        public async Task<BrandDto?> GetByIdAsync(int brandId)
        {
            var brand = await _brandRepository.GetByIdAsync(brandId);
            return brand == null ? null : MapToDto(brand);
        }

        public async Task<BrandDto> CreateAsync(CreateBrandDto dto, int currentUserId)
        {
            var exists = await _brandRepository.ExistsByNameOrSlugAsync(dto.Name, dto.Slug);
            if (exists)
            {
                throw new InvalidOperationException("Brand name or slug already exists.");
            }

            var brand = new Brand
            {
                Name = dto.Name,
                Slug = dto.Slug.ToLower().Trim(),
                Description = dto.Description,
                LogoUrl = dto.LogoUrl,
                IsActive = dto.IsActive,
                CreatedAt = DateTime.UtcNow
            };

            await _brandRepository.AddAsync(brand);

            await _auditLogRepository.AddAsync(new AuditLog
            {
                UserId = currentUserId,
                Action = "CREATE",
                EntityName = "Brands",
                EntityId = brand.BrandId,
                NewValues = $"Name: {brand.Name}, Slug: {brand.Slug}",
                CreatedAt = DateTime.UtcNow
            });

            return MapToDto(brand);
        }

        public async Task UpdateAsync(int brandId, CreateBrandDto dto, int currentUserId)
        {
            var brand = await _brandRepository.GetByIdAsync(brandId);
            if (brand == null)
            {
                throw new KeyNotFoundException($"Brand with ID {brandId} not found.");
            }

            var exists = await _brandRepository.ExistsByNameOrSlugAsync(dto.Name, dto.Slug, brandId);
            if (exists)
            {
                throw new InvalidOperationException("Brand name or slug already exists.");
            }

            string oldValues = $"Name: {brand.Name}, Slug: {brand.Slug}";

            brand.Name = dto.Name;
            brand.Slug = dto.Slug.ToLower().Trim();
            brand.Description = dto.Description;
            brand.LogoUrl = dto.LogoUrl;
            brand.IsActive = dto.IsActive;
            brand.UpdatedAt = DateTime.UtcNow;

            await _brandRepository.UpdateAsync(brand);

            await _auditLogRepository.AddAsync(new AuditLog
            {
                UserId = currentUserId,
                Action = "UPDATE",
                EntityName = "Brands",
                EntityId = brand.BrandId,
                OldValues = oldValues,
                NewValues = $"Name: {brand.Name}, Slug: {brand.Slug}",
                CreatedAt = DateTime.UtcNow
            });
        }

        public async Task DeleteAsync(int brandId, int currentUserId)
        {
            var brand = await _brandRepository.GetByIdAsync(brandId);
            if (brand == null)
            {
                throw new KeyNotFoundException($"Brand with ID {brandId} not found.");
            }

            await _brandRepository.DeleteAsync(brand);

            await _auditLogRepository.AddAsync(new AuditLog
            {
                UserId = currentUserId,
                Action = "DELETE",
                EntityName = "Brands",
                EntityId = brandId,
                OldValues = $"Name: {brand.Name}, Slug: {brand.Slug}",
                CreatedAt = DateTime.UtcNow
            });
        }

        private static BrandDto MapToDto(Brand brand) => new()
        {
            BrandId = brand.BrandId,
            Name = brand.Name,
            Slug = brand.Slug,
            Description = brand.Description,
            LogoUrl = brand.LogoUrl,
            IsActive = brand.IsActive,
            CreatedAt = brand.CreatedAt,
            UpdatedAt = brand.UpdatedAt
        };
    }
}