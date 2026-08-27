using ECommercePlatform.DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.DataAccess.Repositories.Interfaces
{
    public interface IPaymentRepository
    {
        Task<List<Payment>> GetAllAsync();

        Task<Payment?> GetByIdAsync(long id);

        Task<List<Payment>> GetByOrderIdAsync(long orderId);

        Task AddAsync(Payment payment);

        Task UpdateAsync(Payment payment);
    }
}
