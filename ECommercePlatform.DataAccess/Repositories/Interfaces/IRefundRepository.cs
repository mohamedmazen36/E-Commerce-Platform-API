using ECommercePlatform.DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.DataAccess.Repositories.Interfaces
{
    public interface IRefundRepository
    {
        Task<List<Refund>> GetAllAsync();

        Task<Refund?> GetByIdAsync(long id);

        Task<List<Refund>> GetByPaymentIdAsync(long paymentId);

        Task AddAsync(Refund refund);

        Task UpdateAsync(Refund refund);
    }
}
