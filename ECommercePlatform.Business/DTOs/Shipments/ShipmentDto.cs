using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.Business.DTOs.Shipments
{
    public class ShipmentDto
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
    }
}
