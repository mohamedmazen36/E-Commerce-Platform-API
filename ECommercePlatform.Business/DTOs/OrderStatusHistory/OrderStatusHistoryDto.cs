using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.Business.DTOs.OrderStatusHistory
{
    public class OrderStatusHistoryDto
    {
        public long OrderStatusHistoryId { get; set; }
        public long OrderId { get; set; }
        public byte? OldStatus { get; set; }
        public byte NewStatus { get; set; }
        public long? ChangedByUserId { get; set; }
        public string? Notes { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
