using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.Business.DTOs.Refunds
{
    public class UpdateRefundStatusDto
    {
        public byte Status { get; set; }
        public string? ProviderRefundId { get; set; }
        public long? ProcessedByUserId { get; set; }
        public DateTime? ProcessedAt { get; set; }
    }
}
