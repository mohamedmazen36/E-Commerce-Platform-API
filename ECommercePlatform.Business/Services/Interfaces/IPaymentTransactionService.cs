using ECommercePlatform.Business.DTOs.PaymentTransactions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.Business.Services.Interfaces
{
    public interface IPaymentTransactionService
    {
        Task<List<PaymentTransactionDto>> GetAllAsync();

        Task<PaymentTransactionDto?> GetByIdAsync(long id);

        Task<List<PaymentTransactionDto>> GetByPaymentIdAsync(long paymentId);

        Task<PaymentTransactionDto?> AddAsync(CreatePaymentTransactionDto dto);
    }
}
