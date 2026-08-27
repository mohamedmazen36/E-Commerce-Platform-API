using System;
using System.Collections.Generic;

namespace ECommercePlatform.DataAccess.Entities;

public partial class Payment
{
    public long PaymentId { get; set; }

    public long OrderId { get; set; }

    public byte PaymentMethod { get; set; }

    public byte Status { get; set; }

    public decimal Amount { get; set; }

    public string CurrencyCode { get; set; } = null!;

    public string? ProviderName { get; set; }

    public string? IdempotencyKey { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? CompletedAt { get; set; }

    public virtual Order Order { get; set; } = null!;

    public virtual ICollection<PaymentTransaction> PaymentTransactions { get; set; } = new List<PaymentTransaction>();

    public virtual ICollection<Refund> Refunds { get; set; } = new List<Refund>();
}
