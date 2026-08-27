using ECommercePlatform.Business.DTOs.Refunds;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.Business.Services.Interfaces
{
    public interface IRefundService
    {
        Task<List<RefundDto>> GetAllAsync();

        Task<RefundDto?> GetByIdAsync(long id);

        Task<List<RefundDto>> GetByPaymentIdAsync(long paymentId);

        Task<RefundDto?> AddAsync(CreateRefundDto dto);

        Task<bool> UpdateStatusAsync(long id, UpdateRefundStatusDto dto);
    }
}
