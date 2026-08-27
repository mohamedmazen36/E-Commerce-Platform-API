using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.Business.DTOs.InventoryReservations
{
    public class InventoryReservationRequestDto
    {
        public long InventoryId { get; set; }
        public long OrderId { get; set; }
        public int Quantity { get; set; }
        public byte Status { get; set; }
        public DateTime? ExpiresAt { get; set; }
    }
}
