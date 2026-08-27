using System;
using System.Collections.Generic;

namespace ECommercePlatform.DataAccess.Entities;

public partial class Refund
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

    public virtual Payment Payment { get; set; } = null!;

    public virtual User? ProcessedByUser { get; set; }
}
