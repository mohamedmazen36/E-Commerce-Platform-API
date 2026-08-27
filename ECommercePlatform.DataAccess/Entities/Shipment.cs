using System;
using System.Collections.Generic;

namespace ECommercePlatform.DataAccess.Entities;

public partial class Shipment
{
    public long ShipmentId { get; set; }

    public long OrderId { get; set; }

    public int ShippingMethodId { get; set; }

    public string? TrackingNumber { get; set; }

    public byte Status { get; set; }

    public DateTime? ShippedAt { get; set; }

    public DateTime? DeliveredAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual Order Order { get; set; } = null!;

    public virtual ICollection<ShipmentTrackingEvent> ShipmentTrackingEvents { get; set; } = new List<ShipmentTrackingEvent>();

    public virtual ShippingMethod ShippingMethod { get; set; } = null!;
}
