using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.Business.DTOs.CouponUsages
{
    public class CouponUsageRequestDto
    {
        public long CouponId { get; set; }
        public long UserId { get; set; }
        public long OrderId { get; set; }
        public decimal DiscountAmount { get; set; }
    }
}
