using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.Business.DTOs.CartItem
{
    public class CartItemDto
    {
        public long CartItemId { get; set; }
        public long CartId { get; set; }
        public long ProductVariantId { get; set; }
        public int Quantity { get; set; }
        public DateTime AddedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
