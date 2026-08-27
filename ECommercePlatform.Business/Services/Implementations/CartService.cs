using ECommercePlatform.Business.DTOs.Carts;
using ECommercePlatform.Business.Services.Interfaces;
using ECommercePlatform.DataAccess.Entities;
using ECommercePlatform.DataAccess.Repositories.Interfaces;

namespace ECommercePlatform.Business.Services.Implementations
{
    public class CartService : ICartService
    {
        private readonly ICartRepository _cartRepository;
        private readonly IAuditLogRepository _auditLogRepository;

        public CartService(ICartRepository cartRepository, IAuditLogRepository auditLogRepository)
        {
            _cartRepository = cartRepository;
            _auditLogRepository = auditLogRepository;
        }

        public async Task<List<CartDto>> GetAllAsync()
        {
            var carts = await _cartRepository.GetAllAsync();
            return carts.Select(MapToDto).ToList();
        }

        public async Task<CartDto?> GetByIdAsync(long cartId)
        {
            var cart = await _cartRepository.GetByIdAsync(cartId);
            return cart == null ? null : MapToDto(cart);
        }

        public async Task<CartDto?> GetByUserIdAsync(long userId)
        {
            var cart = await _cartRepository.GetByUserIdAsync(userId);
            return cart == null ? null : MapToDto(cart);
        }

        public async Task<CartDto> CreateAsync(CreateCartDto dto, int currentUserId)
        {
            var existingCart = await _cartRepository.GetByUserIdAsync(dto.UserId);
            if (existingCart != null)
            {
                throw new InvalidOperationException($"User with ID {dto.UserId} already has an active cart.");
            }

            var cart = new Cart
            {
                UserId = dto.UserId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            await _cartRepository.AddAsync(cart);

            await _auditLogRepository.AddAsync(new AuditLog
            {
                UserId = currentUserId,
                Action = "CREATE",
                EntityName = "Carts",
                EntityId = (int)cart.CartId,
                NewValues = $"UserId: {cart.UserId}",
                CreatedAt = DateTime.UtcNow
            });

            return MapToDto(cart);
        }

        public async Task DeleteAsync(long cartId, int currentUserId)
        {
            var cart = await _cartRepository.GetByIdAsync(cartId);
            if (cart == null)
            {
                throw new KeyNotFoundException($"Cart with ID {cartId} not found.");
            }

            await _cartRepository.DeleteAsync(cart);

            await _auditLogRepository.AddAsync(new AuditLog
            {
                UserId = currentUserId,
                Action = "DELETE",
                EntityName = "Carts",
                EntityId = (int)cartId,
                OldValues = $"UserId: {cart.UserId}",
                CreatedAt = DateTime.UtcNow
            });
        }

        private static CartDto MapToDto(Cart cart) => new()
        {
            CartId = cart.CartId,
            UserId = cart.UserId,
            CreatedAt = cart.CreatedAt,
            UpdatedAt = cart.UpdatedAt
        };
    }
}