using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.Business.DTOs.Refunds
{
    public class RefundDto
    {
        public long RefundId { get; set; }
        public long PaymentId { get; set; }
        public decimal Amount { get; set; }
        public byte Status { get; set; }
        public string? Reason { get; set; }
        public string? ProviderRefundId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? ProcessedAt { get; set; }
        public long? ProcessedByUserId { get; set; }
    }
}
