using System;
using System.Collections.Generic;

namespace ECommercePlatform.DataAccess.Entities;

public partial class ShippingMethod
{
    public int ShippingMethodId { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public decimal Cost { get; set; }

    public int? EstimatedMinDays { get; set; }

    public int? EstimatedMaxDays { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<Shipment> Shipments { get; set; } = new List<Shipment>();
}
