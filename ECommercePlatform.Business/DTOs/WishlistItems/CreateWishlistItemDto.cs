using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.Business.DTOs.WishlistItems
{
    public class CreateWishlistItemDto
    {
        public long WishlistId { get; set; }
        public long ProductId { get; set; }
    }
}
