using ECommercePlatform.DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.DataAccess.Repositories.Interfaces
{
    public interface ICartItemRepository
    {
        Task<CartItem?> GetByIdAsync(long cartItemId);
        Task<List<CartItem>> GetByCartIdAsync(long cartId);
        Task<CartItem?> GetByCartAndVariantAsync(long cartId, long productVariantId);
        Task AddAsync(CartItem cartItem);
        Task UpdateAsync(CartItem cartItem);
        Task DeleteAsync(CartItem cartItem);
    }
}
