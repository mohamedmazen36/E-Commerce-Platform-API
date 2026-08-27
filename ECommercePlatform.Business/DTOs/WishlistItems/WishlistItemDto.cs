using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.Business.DTOs.WishlistItems
{
    public class WishlistItemDto
    {
        public long WishlistItemId { get; set; }
        public long WishlistId { get; set; }
        public long ProductId { get; set; }
        public DateTime AddedAt { get; set; }
    }
}
