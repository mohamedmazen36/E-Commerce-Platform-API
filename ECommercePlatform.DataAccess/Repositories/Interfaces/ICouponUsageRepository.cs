using ECommercePlatform.DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.DataAccess.Repositories.Interfaces
{
    public interface ICouponUsageRepository
    {
        Task<CouponUsage?> GetByIdAsync(long id);

        Task<CouponUsage?> GetByOrderIdAsync(long orderId);

        Task<List<CouponUsage>> GetByUserIdAsync(long userId);

        Task AddAsync(CouponUsage couponUsage);

        Task<bool> DeleteAsync(CouponUsage couponUsage);
    }
}
