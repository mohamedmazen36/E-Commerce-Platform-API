using ECommercePlatform.Business.DTOs.Coupons;

namespace ECommercePlatform.Business.Services.Interfaces
{
    public interface ICouponService
    {
        Task<List<CouponDto>> GetAllAsync();

        Task<CouponDto?> GetByIdAsync(long id);

        Task<CouponDto?> GetByCodeAsync(string code);

        Task<CouponDto?> AddAsync(CouponRequestDto dto);

        Task<bool> UpdateAsync(long id, CouponRequestDto dto);

        Task<bool> DeleteAsync(long id);
    }
}