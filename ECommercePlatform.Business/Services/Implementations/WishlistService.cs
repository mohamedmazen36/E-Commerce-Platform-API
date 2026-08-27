using ECommercePlatform.Business.DTOs.Wishlists;
using ECommercePlatform.Business.Services.Interfaces;
using ECommercePlatform.DataAccess.Entities;
using ECommercePlatform.DataAccess.Repositories.Interfaces;

namespace ECommercePlatform.Business.Services.Implementations
{
    public class WishlistService : IWishlistService
    {
        private readonly IWishlistRepository _wishlistRepository;
        private readonly IUserRepository _userRepository;
        private readonly IAuditLogRepository _auditLogRepository;

        public WishlistService(
            IWishlistRepository wishlistRepository,
            IUserRepository userRepository,
            IAuditLogRepository auditLogRepository)
        {
            _wishlistRepository = wishlistRepository;
            _userRepository = userRepository;
            _auditLogRepository = auditLogRepository;
        }

        public async Task<List<WishlistDto>> GetAllAsync()
        {
            var wishlists = await _wishlistRepository.GetAllAsync();
            return wishlists.Select(MapToDto).ToList();
        }

        public async Task<WishlistDto?> GetByIdAsync(long wishlistId)
        {
            var wishlist = await _wishlistRepository.GetByIdAsync(wishlistId);
            return wishlist == null ? null : MapToDto(wishlist);
        }

        public async Task<WishlistDto?> GetByUserIdAsync(long userId)
        {
            var wishlist = await _wishlistRepository.GetByUserIdAsync(userId);
            return wishlist == null ? null : MapToDto(wishlist);
        }

        public async Task<WishlistDto> CreateAsync(CreateWishlistDto dto, int currentUserId)
        {
            var userExists = await _userRepository.GetByIdAsync((int)dto.UserId);
            if (userExists == null)
            {
                throw new KeyNotFoundException($"User with ID {dto.UserId} not found.");
            }

            if (await _wishlistRepository.ExistsByUserIdAsync(dto.UserId))
            {
                throw new InvalidOperationException($"A wishlist already exists for User ID {dto.UserId}.");
            }

            var wishlist = new Wishlist
            {
                UserId = dto.UserId,
                CreatedAt = DateTime.UtcNow
            };

            await _wishlistRepository.AddAsync(wishlist);

            await _auditLogRepository.AddAsync(new AuditLog
            {
                UserId = currentUserId,
                Action = "CREATE",
                EntityName = "Wishlists",
                EntityId = (int)wishlist.WishlistId,
                NewValues = $"UserId: {wishlist.UserId}",
                CreatedAt = DateTime.UtcNow
            });

            return MapToDto(wishlist);
        }

        public async Task DeleteAsync(long wishlistId, int currentUserId)
        {
            var wishlist = await _wishlistRepository.GetByIdAsync(wishlistId);
            if (wishlist == null)
            {
                throw new KeyNotFoundException($"Wishlist with ID {wishlistId} not found.");
            }

            await _wishlistRepository.DeleteAsync(wishlist);

            await _auditLogRepository.AddAsync(new AuditLog
            {
                UserId = currentUserId,
                Action = "DELETE",
                EntityName = "Wishlists",
                EntityId = (int)wishlistId,
                OldValues = $"UserId: {wishlist.UserId}",
                CreatedAt = DateTime.UtcNow
            });
        }

        private static WishlistDto MapToDto(Wishlist wishlist) => new()
        {
            WishlistId = wishlist.WishlistId,
            UserId = wishlist.UserId,
            CreatedAt = wishlist.CreatedAt,
            UpdatedAt = wishlist.UpdatedAt
        };
    }
}