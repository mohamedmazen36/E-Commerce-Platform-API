using System;
using System.Collections.Generic;

namespace ECommercePlatform.DataAccess.Entities;

public partial class PaymentTransaction
{
    public long PaymentTransactionId { get; set; }

    public long PaymentId { get; set; }

    public byte TransactionType { get; set; }

    public byte Status { get; set; }

    public decimal Amount { get; set; }

    public string? ProviderTransactionId { get; set; }

    public string? FailureReason { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Payment Payment { get; set; } = null!;
}
