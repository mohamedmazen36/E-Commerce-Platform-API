using System;
using ECommercePlatform.Business.DTOs.CartItem;

namespace ECommercePlatform.Business.Services.Interfaces
{
    public interface ICartItemService
    {
        Task<CartItemDto?> GetByIdAsync(long cartItemId);
        Task<List<CartItemDto>> GetByCartIdAsync(long cartId);
        Task<CartItemDto> CreateAsync(CreateCartItemDto dto);
        Task<CartItemDto?> UpdateAsync(long cartItemId, UpdateCartItemDto dto);
        Task<bool> DeleteAsync(long cartItemId);
    }
}