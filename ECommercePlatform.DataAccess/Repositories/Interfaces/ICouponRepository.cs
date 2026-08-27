using ECommercePlatform.DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.DataAccess.Repositories.Interfaces
{
    public interface ICouponRepository
    {
        Task<List<Coupon>> GetAllAsync();

        Task<Coupon?> GetByIdAsync(long id);

        Task<Coupon?> GetByCodeAsync(string code);

        Task AddAsync(Coupon coupon);

        Task UpdateAsync(Coupon coupon);

        Task<bool> DeleteAsync(Coupon coupon);
    }
}
