using System;
using System.Collections.Generic;

namespace ECommercePlatform.DataAccess.Entities;

public partial class InventoryReservation
{
    public long InventoryReservationId { get; set; }

    public long InventoryId { get; set; }

    public long OrderId { get; set; }

    public int Quantity { get; set; }

    public byte Status { get; set; }

    public DateTime? ExpiresAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? ReleasedAt { get; set; }

    public virtual Inventory Inventory { get; set; } = null!;

    public virtual Order Order { get; set; } = null!;
}
