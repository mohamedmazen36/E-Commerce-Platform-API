using System;
using System.Collections.Generic;

namespace ECommercePlatform.DataAccess.Entities;

public partial class InventoryTransaction
{
    public long InventoryTransactionId { get; set; }

    public long InventoryId { get; set; }

    public byte TransactionType { get; set; }

    public int Quantity { get; set; }

    public string? ReferenceType { get; set; }

    public long? ReferenceId { get; set; }

    public string? Notes { get; set; }

    public long? CreatedByUserId { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual User? CreatedByUser { get; set; }

    public virtual Inventory Inventory { get; set; } = null!;
}
