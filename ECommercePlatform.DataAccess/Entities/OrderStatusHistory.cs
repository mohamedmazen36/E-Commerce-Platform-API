using System;
using System.Collections.Generic;

namespace ECommercePlatform.DataAccess.Entities;

public partial class OrderStatusHistory
{
    public long OrderStatusHistoryId { get; set; }

    public long OrderId { get; set; }

    public byte? OldStatus { get; set; }

    public byte NewStatus { get; set; }

    public long? ChangedByUserId { get; set; }

    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual User? ChangedByUser { get; set; }

    public virtual Order Order { get; set; } = null!;
}
