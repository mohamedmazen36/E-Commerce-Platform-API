using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.Business.DTOs.CouponUsages
{
    public class CouponUsageDto
    {
        public long CouponUsageId { get; set; }
        public long CouponId { get; set; }
        public long UserId { get; set; }
        public long OrderId { get; set; }
        public decimal DiscountAmount { get; set; }
        public DateTime UsedAt { get; set; }
    }
}
