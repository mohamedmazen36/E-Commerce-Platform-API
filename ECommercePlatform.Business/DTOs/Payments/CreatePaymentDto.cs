using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.Business.DTOs.Payments
{
    public class CreatePaymentDto
    {
        public long OrderId { get; set; }
        public byte PaymentMethod { get; set; }
        public byte Status { get; set; }
        public decimal Amount { get; set; }
        public string? CurrencyCode { get; set; }
        public string? ProviderName { get; set; }
        public string? IdempotencyKey { get; set; }
    }
}
