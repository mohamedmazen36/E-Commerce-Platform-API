using ECommercePlatform.DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.DataAccess.Repositories.Interfaces
{
    public interface IPaymentTransactionRepository
    {
        Task<List<PaymentTransaction>> GetAllAsync();

        Task<PaymentTransaction?> GetByIdAsync(long id);

        Task<List<PaymentTransaction>> GetByPaymentIdAsync(long paymentId);

        Task AddAsync(PaymentTransaction transaction);
    }
}
