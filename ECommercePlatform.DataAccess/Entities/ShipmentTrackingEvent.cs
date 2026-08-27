using System;
using System.Collections.Generic;

namespace ECommercePlatform.DataAccess.Entities;

public partial class ShipmentTrackingEvent
{
    public long ShipmentTrackingEventId { get; set; }

    public long ShipmentId { get; set; }

    public byte Status { get; set; }

    public string? Location { get; set; }

    public string? Description { get; set; }

    public DateTime EventAt { get; set; }

    public virtual Shipment Shipment { get; set; } = null!;
}
