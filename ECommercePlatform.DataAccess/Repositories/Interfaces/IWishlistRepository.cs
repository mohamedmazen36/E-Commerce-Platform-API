using ECommercePlatform.DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.DataAccess.Repositories.Interfaces
{
    public interface IWishlistRepository
    {
        Task<List<Wishlist>> GetAllAsync();
        Task<Wishlist?> GetByIdAsync(long wishlistId);
        Task<Wishlist?> GetByUserIdAsync(long userId);
        Task AddAsync(Wishlist wishlist);
        Task DeleteAsync(Wishlist wishlist);
        Task<bool> ExistsByUserIdAsync(long userId);
    }
}
