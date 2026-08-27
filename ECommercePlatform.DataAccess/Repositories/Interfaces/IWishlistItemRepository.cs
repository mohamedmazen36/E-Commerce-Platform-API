using ECommercePlatform.DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.DataAccess.Repositories.Interfaces
{
    public interface IWishlistItemRepository
    {
        Task<List<WishlistItem>> GetAllAsync();
        Task<List<WishlistItem>> GetByWishlistIdAsync(long wishlistId);
        Task<WishlistItem?> GetByIdAsync(long wishlistItemId);
        Task AddAsync(WishlistItem wishlistItem);
        Task DeleteAsync(WishlistItem wishlistItem);
        Task<bool> ExistsByWishlistAndProductAsync(long wishlistId, long productId);
    }
}
