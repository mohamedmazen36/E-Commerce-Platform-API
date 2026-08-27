using ECommercePlatform.Business.DTOs.WishlistItems;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.Business.Services.Interfaces
{
    public interface IWishlistItemService
    {
        Task<List<WishlistItemDto>> GetAllAsync();
        Task<List<WishlistItemDto>> GetByWishlistIdAsync(long wishlistId);
        Task<WishlistItemDto?> GetByIdAsync(long wishlistItemId);
        Task<WishlistItemDto> CreateAsync(CreateWishlistItemDto dto, int currentUserId);
        Task DeleteAsync(long wishlistItemId, int currentUserId);
    }
}
