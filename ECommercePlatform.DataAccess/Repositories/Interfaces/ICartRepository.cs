using ECommercePlatform.DataAccess.Entities;

namespace ECommercePlatform.DataAccess.Repositories.Interfaces
{
    public interface ICartRepository
    {
        Task<List<Cart>> GetAllAsync();
        Task<Cart?> GetByUserIdAsync(long userId);
        Task<Cart?> GetByIdAsync(long cartId);
        Task AddAsync(Cart cart);
        Task UpdateAsync(Cart cart);
        Task DeleteAsync(Cart cart);
    }
}