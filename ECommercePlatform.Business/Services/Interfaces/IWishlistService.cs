using ECommercePlatform.Business.DTOs.Wishlists;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.Business.Services.Interfaces
{
    public interface IWishlistService
    {
        Task<List<WishlistDto>> GetAllAsync();
        Task<WishlistDto?> GetByIdAsync(long wishlistId);
        Task<WishlistDto?> GetByUserIdAsync(long userId);
        Task<WishlistDto> CreateAsync(CreateWishlistDto dto, int currentUserId);
        Task DeleteAsync(long wishlistId, int currentUserId);
    }
}
