using ECommercePlatform.DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.DataAccess.Repositories.Interfaces
{
    public interface IReviewRepository
    {
        Task<List<Review>> GetAllAsync();

        Task<Review?> GetByIdAsync(long id);

        Task<List<Review>> GetByProductIdAsync(long productId);

        Task<List<Review>> GetByUserIdAsync(long userId);

        Task<Review?> GetByUserAndProductAsync(long userId, long productId);

        Task AddAsync(Review review);

        Task UpdateAsync(Review review);

        Task<bool> DeleteAsync(Review review);
    }
}
