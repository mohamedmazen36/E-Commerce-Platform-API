using System;
using System.Collections.Generic;

namespace ECommercePlatform.DataAccess.Entities;

public partial class WishlistItem
{
    public long WishlistItemId { get; set; }

    public long WishlistId { get; set; }

    public long ProductId { get; set; }

    public DateTime AddedAt { get; set; }

    public virtual Product Product { get; set; } = null!;

    public virtual Wishlist Wishlist { get; set; } = null!;
}
