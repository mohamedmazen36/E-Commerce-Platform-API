using ECommercePlatform.Business.DTOs.WishlistItems;
using ECommercePlatform.Business.Services.Interfaces;
using ECommercePlatform.DataAccess.Entities;
using ECommercePlatform.DataAccess.Repositories.Interfaces;

namespace ECommercePlatform.Business.Services.Implementations
{
    public class WishlistItemService : IWishlistItemService
    {
        private readonly IWishlistItemRepository _wishlistItemRepository;
        private readonly IWishlistRepository _wishlistRepository;
        private readonly IProductRepository _productRepository;
        private readonly IAuditLogRepository _auditLogRepository;

        public WishlistItemService(
            IWishlistItemRepository wishlistItemRepository,
            IWishlistRepository wishlistRepository,
            IProductRepository productRepository,
            IAuditLogRepository auditLogRepository)
        {
            _wishlistItemRepository = wishlistItemRepository;
            _wishlistRepository = wishlistRepository;
            _productRepository = productRepository;
            _auditLogRepository = auditLogRepository;
        }

        public async Task<List<WishlistItemDto>> GetAllAsync()
        {
            var items = await _wishlistItemRepository.GetAllAsync();
            return items.Select(MapToDto).ToList();
        }

        public async Task<List<WishlistItemDto>> GetByWishlistIdAsync(long wishlistId)
        {
            var items = await _wishlistItemRepository.GetByWishlistIdAsync(wishlistId);
            return items.Select(MapToDto).ToList();
        }

        public async Task<WishlistItemDto?> GetByIdAsync(long wishlistItemId)
        {
            var item = await _wishlistItemRepository.GetByIdAsync(wishlistItemId);
            return item == null ? null : MapToDto(item);
        }

        public async Task<WishlistItemDto> CreateAsync(CreateWishlistItemDto dto, int currentUserId)
        {
            var wishlistExists = await _wishlistRepository.GetByIdAsync(dto.WishlistId);
            if (wishlistExists == null)
            {
                throw new KeyNotFoundException($"Wishlist with ID {dto.WishlistId} not found.");
            }

            var productExists = await _productRepository.GetByIdAsync(dto.ProductId);
            if (productExists == null)
            {
                throw new KeyNotFoundException($"Product with ID {dto.ProductId} not found.");
            }

            if (await _wishlistItemRepository.ExistsByWishlistAndProductAsync(dto.WishlistId, dto.ProductId))
            {
                throw new InvalidOperationException($"Product ID {dto.ProductId} is already in Wishlist ID {dto.WishlistId}.");
            }

            var item = new WishlistItem
            {
                WishlistId = dto.WishlistId,
                ProductId = dto.ProductId,
                AddedAt = DateTime.UtcNow
            };

            await _wishlistItemRepository.AddAsync(item);

            await _auditLogRepository.AddAsync(new AuditLog
            {
                UserId = currentUserId,
                Action = "CREATE",
                EntityName = "WishlistItems",
                EntityId = (int)item.WishlistItemId,
                NewValues = $"WishlistId: {item.WishlistId}, ProductId: {item.ProductId}",
                CreatedAt = DateTime.UtcNow
            });

            return MapToDto(item);
        }

        public async Task DeleteAsync(long wishlistItemId, int currentUserId)
        {
            var item = await _wishlistItemRepository.GetByIdAsync(wishlistItemId);
            if (item == null)
            {
                throw new KeyNotFoundException($"Wishlist item with ID {wishlistItemId} not found.");
            }

            await _wishlistItemRepository.DeleteAsync(item);

            await _auditLogRepository.AddAsync(new AuditLog
            {
                UserId = currentUserId,
                Action = "DELETE",
                EntityName = "WishlistItems",
                EntityId = (int)wishlistItemId,
                OldValues = $"WishlistId: {item.WishlistId}, ProductId: {item.ProductId}",
                CreatedAt = DateTime.UtcNow
            });
        }

        private static WishlistItemDto MapToDto(WishlistItem item) => new()
        {
            WishlistItemId = item.WishlistItemId,
            WishlistId = item.WishlistId,
            ProductId = item.ProductId,
            AddedAt = item.AddedAt
        };
    }
}