using ECommercePlatform.Business.DTOs.ProductImages;
using ECommercePlatform.Business.Services.Interfaces;
using ECommercePlatform.DataAccess.Entities;
using ECommercePlatform.DataAccess.Repositories.Interfaces;

namespace ECommercePlatform.Business.Services.Implementations
{
    public class ProductImageService : IProductImageService
    {
        private readonly IProductImageRepository _productImageRepository;
        private readonly IProductRepository _productRepository;
        private readonly IAuditLogRepository _auditLogRepository;

        public ProductImageService(
            IProductImageRepository productImageRepository,
            IProductRepository productRepository,
            IAuditLogRepository auditLogRepository)
        {
            _productImageRepository = productImageRepository;
            _productRepository = productRepository;
            _auditLogRepository = auditLogRepository;
        }

        public async Task<List<ProductImageDto>> GetAllAsync()
        {
            var images = await _productImageRepository.GetAllAsync();
            return images.Select(MapToDto).ToList();
        }

        public async Task<List<ProductImageDto>> GetByProductIdAsync(long productId)
        {
            var images = await _productImageRepository.GetByProductIdAsync(productId);
            return images.Select(MapToDto).ToList();
        }

        public async Task<ProductImageDto?> GetByIdAsync(long productImageId)
        {
            var image = await _productImageRepository.GetByIdAsync(productImageId);
            return image == null ? null : MapToDto(image);
        }

        public async Task<ProductImageDto> CreateAsync(CreateProductImageDto dto, int currentUserId)
        {
            var product = await _productRepository.GetByIdAsync(dto.ProductId);
            if (product == null)
            {
                throw new KeyNotFoundException($"Product with ID {dto.ProductId} not found.");
            }

            var image = new ProductImage
            {
                ProductId = dto.ProductId,
                ImageUrl = dto.ImageUrl,
                AltText = dto.AltText,
                SortOrder = dto.SortOrder,
                IsPrimary = dto.IsPrimary,
                CreatedAt = DateTime.UtcNow
            };

            await _productImageRepository.AddAsync(image);

            await _auditLogRepository.AddAsync(new AuditLog
            {
                UserId = currentUserId,
                Action = "CREATE",
                EntityName = "ProductImages",
                EntityId = (int)image.ProductImageId,
                NewValues = $"ProductId: {image.ProductId}, ImageUrl: {image.ImageUrl}",
                CreatedAt = DateTime.UtcNow
            });

            return MapToDto(image);
        }

        public async Task UpdateAsync(long productImageId, CreateProductImageDto dto, int currentUserId)
        {
            var image = await _productImageRepository.GetByIdAsync(productImageId);
            if (image == null)
            {
                throw new KeyNotFoundException($"Product Image with ID {productImageId} not found.");
            }

            var oldValues = $"ImageUrl: {image.ImageUrl}, SortOrder: {image.SortOrder}, IsPrimary: {image.IsPrimary}";

            image.ProductId = dto.ProductId;
            image.ImageUrl = dto.ImageUrl;
            image.AltText = dto.AltText;
            image.SortOrder = dto.SortOrder;
            image.IsPrimary = dto.IsPrimary;

            await _productImageRepository.UpdateAsync(image);

            await _auditLogRepository.AddAsync(new AuditLog
            {
                UserId = currentUserId,
                Action = "UPDATE",
                EntityName = "ProductImages",
                EntityId = (int)productImageId,
                OldValues = oldValues,
                NewValues = $"ImageUrl: {image.ImageUrl}, SortOrder: {image.SortOrder}, IsPrimary: {image.IsPrimary}",
                CreatedAt = DateTime.UtcNow
            });
        }

        public async Task DeleteAsync(long productImageId, int currentUserId)
        {
            var image = await _productImageRepository.GetByIdAsync(productImageId);
            if (image == null)
            {
                throw new KeyNotFoundException($"Product Image with ID {productImageId} not found.");
            }

            await _productImageRepository.DeleteAsync(image);

            await _auditLogRepository.AddAsync(new AuditLog
            {
                UserId = currentUserId,
                Action = "DELETE",
                EntityName = "ProductImages",
                EntityId = (int)productImageId,
                OldValues = $"ProductId: {image.ProductId}, ImageUrl: {image.ImageUrl}",
                CreatedAt = DateTime.UtcNow
            });
        }

        private static ProductImageDto MapToDto(ProductImage image) => new()
        {
            ProductImageId = image.ProductImageId,
            ProductId = image.ProductId,
            ImageUrl = image.ImageUrl,
            AltText = image.AltText,
            SortOrder = image.SortOrder,
            IsPrimary = image.IsPrimary,
            CreatedAt = image.CreatedAt
        };
    }
}