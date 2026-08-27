using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.Business.DTOs.PaymentTransactions
{
    public class CreatePaymentTransactionDto
    {
        public long PaymentId { get; set; }
        public byte TransactionType { get; set; }
        public byte Status { get; set; }
        public decimal Amount { get; set; }
        public string? ProviderTransactionId { get; set; }
        public string? FailureReason { get; set; }
    }
}
