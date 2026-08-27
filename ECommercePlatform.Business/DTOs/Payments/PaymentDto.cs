using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.Business.DTOs.Payments
{
    public class PaymentDto
    {
        public long PaymentId { get; set; }
        public long OrderId { get; set; }
        public byte PaymentMethod { get; set; }
        public byte Status { get; set; }
        public decimal Amount { get; set; }
        public string CurrencyCode { get; set; } = "EGP";
        public string? ProviderName { get; set; }
        public string? IdempotencyKey { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
    }
}
