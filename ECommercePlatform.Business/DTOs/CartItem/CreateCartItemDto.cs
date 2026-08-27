using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.Business.DTOs.CartItem
{
    public class CreateCartItemDto
    {
        public long CartId { get; set; }
        public long ProductVariantId { get; set; }
        public int Quantity { get; set; }
    }
}
