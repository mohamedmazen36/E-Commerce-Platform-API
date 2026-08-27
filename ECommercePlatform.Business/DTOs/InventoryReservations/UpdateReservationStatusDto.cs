using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.Business.DTOs.InventoryReservations
{
    public class UpdateReservationStatusDto
    {
        public byte Status { get; set; }
        public DateTime? ReleasedAt { get; set; }
    }
}
