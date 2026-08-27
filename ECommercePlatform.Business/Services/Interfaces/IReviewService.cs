using ECommercePlatform.Business.DTOs.Reviews;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.Business.Services.Interfaces
{
    public interface IReviewService
    {
        Task<List<ReviewDto>> GetAllAsync();

        Task<ReviewDto?> GetByIdAsync(long id);

        Task<List<ReviewDto>> GetByProductIdAsync(long productId);

        Task<List<ReviewDto>> GetByUserIdAsync(long userId);

        Task<ReviewDto?> AddAsync(ReviewRequestDto dto);

        Task<bool> UpdateAsync(long id, ReviewRequestDto dto);

        Task<bool> DeleteAsync(long id);
    }
}
