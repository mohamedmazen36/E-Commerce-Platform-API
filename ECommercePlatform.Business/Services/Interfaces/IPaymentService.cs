using ECommercePlatform.Business.DTOs.Payments;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.Business.Services.Interfaces
{
    public interface IPaymentService
    {
        Task<List<PaymentDto>> GetAllAsync();

        Task<PaymentDto?> GetByIdAsync(long id);

        Task<List<PaymentDto>> GetByOrderIdAsync(long orderId);

        Task<PaymentDto?> AddAsync(CreatePaymentDto dto);

        Task<bool> UpdateStatusAsync(long id, UpdatePaymentStatusDto dto);
    }
}
