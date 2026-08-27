using ECommercePlatform.Business.DTOs.Products;
using ECommercePlatform.Business.Services.Interfaces;
using ECommercePlatform.DataAccess.Entities;
using ECommercePlatform.DataAccess.Repositories.Interfaces;

namespace ECommercePlatform.Business.Services.Implementations
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;
        private readonly IAuditLogRepository _auditLogRepository;

        public ProductService(IProductRepository productRepository, IAuditLogRepository auditLogRepository)
        {
            _productRepository = productRepository;
            _auditLogRepository = auditLogRepository;
        }

        public async Task<List<ProductDto>> GetAllAsync()
        {
            var products = await _productRepository.GetAllAsync();
            return products.Select(MapToDto).ToList();
        }

        public async Task<ProductDto?> GetByIdAsync(long productId)
        {
            var product = await _productRepository.GetByIdAsync(productId);
            return product == null ? null : MapToDto(product);
        }

        public async Task<ProductDto> CreateAsync(CreateProductDto dto, int currentUserId)
        {
            if (await _productRepository.ExistsBySlugAsync(dto.Slug))
            {
                throw new InvalidOperationException($"Product with slug '{dto.Slug}' already exists.");
            }

            var product = new Product
            {
                BrandId = dto.BrandId,
                Name = dto.Name,
                Slug = dto.Slug,
                Description = dto.Description,
                IsActive = dto.IsActive,
                IsFeatured = dto.IsFeatured,
                CreatedAt = DateTime.UtcNow
            };

            await _productRepository.AddAsync(product);

            await _auditLogRepository.AddAsync(new AuditLog
            {
                UserId = currentUserId,
                Action = "CREATE",
                EntityName = "Products",
                EntityId = (int)product.ProductId,
                NewValues = $"Name: {product.Name}, Slug: {product.Slug}",
                CreatedAt = DateTime.UtcNow
            });

            return MapToDto(product);
        }

        public async Task UpdateAsync(long productId, CreateProductDto dto, int currentUserId)
        {
            var product = await _productRepository.GetByIdAsync(productId);
            if (product == null)
            {
                throw new KeyNotFoundException($"Product with ID {productId} not found.");
            }

            if (await _productRepository.ExistsBySlugAsync(dto.Slug, productId))
            {
                throw new InvalidOperationException($"Product with slug '{dto.Slug}' already exists.");
            }

            var oldValues = $"Name: {product.Name}, Slug: {product.Slug}, IsActive: {product.IsActive}";

            product.BrandId = dto.BrandId;
            product.Name = dto.Name;
            product.Slug = dto.Slug;
            product.Description = dto.Description;
            product.IsActive = dto.IsActive;
            product.IsFeatured = dto.IsFeatured;
            product.UpdatedAt = DateTime.UtcNow;

            await _productRepository.UpdateAsync(product);

            await _auditLogRepository.AddAsync(new AuditLog
            {
                UserId = currentUserId,
                Action = "UPDATE",
                EntityName = "Products",
                EntityId = (int)productId,
                OldValues = oldValues,
                NewValues = $"Name: {product.Name}, Slug: {product.Slug}, IsActive: {product.IsActive}",
                CreatedAt = DateTime.UtcNow
            });
        }

        public async Task DeleteAsync(long productId, int currentUserId)
        {
            var product = await _productRepository.GetByIdAsync(productId);
            if (product == null)
            {
                throw new KeyNotFoundException($"Product with ID {productId} not found.");
            }

            await _productRepository.DeleteAsync(product);

            await _auditLogRepository.AddAsync(new AuditLog
            {
                UserId = currentUserId,
                Action = "DELETE",
                EntityName = "Products",
                EntityId = (int)productId,
                OldValues = $"Name: {product.Name}, Slug: {product.Slug}",
                CreatedAt = DateTime.UtcNow
            });
        }

        private static ProductDto MapToDto(Product product) => new()
        {
            ProductId = product.ProductId,
            BrandId = product.BrandId,
            BrandName = product.Brand?.Name,
            Name = product.Name,
            Slug = product.Slug,
            Description = product.Description,
            IsActive = product.IsActive,
            IsFeatured = product.IsFeatured,
            CreatedAt = product.CreatedAt,
            UpdatedAt = product.UpdatedAt
        };
    }
}