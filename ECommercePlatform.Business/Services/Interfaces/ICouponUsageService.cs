using ECommercePlatform.Business.DTOs.CouponUsages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.Business.Services.Interfaces
{
    public interface ICouponUsageService
    {
        Task<CouponUsageDto?> GetByIdAsync(long id);

        Task<CouponUsageDto?> GetByOrderIdAsync(long orderId);

        Task<List<CouponUsageDto>> GetByUserIdAsync(long userId);

        Task<CouponUsageDto?> AddAsync(CouponUsageRequestDto dto);

        Task<bool> DeleteAsync(long id);
    }
}
