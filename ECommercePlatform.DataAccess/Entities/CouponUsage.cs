using System;
using System.Collections.Generic;

namespace ECommercePlatform.DataAccess.Entities;

public partial class CouponUsage
{
    public long CouponUsageId { get; set; }

    public long CouponId { get; set; }

    public long UserId { get; set; }

    public long OrderId { get; set; }

    public decimal DiscountAmount { get; set; }

    public DateTime UsedAt { get; set; }

    public virtual Coupon Coupon { get; set; } = null!;

    public virtual Order Order { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
