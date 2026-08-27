using System;
using System.Collections.Generic;

namespace ECommercePlatform.DataAccess.Entities;

public partial class ProductCategory
{
    public long ProductId { get; set; }

    public int CategoryId { get; set; }

    public bool IsPrimary { get; set; }

    public virtual Category Category { get; set; } = null!;

    public virtual Product Product { get; set; } = null!;
}
