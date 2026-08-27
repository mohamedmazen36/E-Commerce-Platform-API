using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.Business.DTOs.ShipmentTrackingEvents
{
    public class ShipmentTrackingEventDto
    {
        public long ShipmentTrackingEventId { get; set; }
        public long ShipmentId { get; set; }
        public byte Status { get; set; }
        public string? Location { get; set; }
        public string? Description { get; set; }
        public DateTime EventAt { get; set; }
    }
}
