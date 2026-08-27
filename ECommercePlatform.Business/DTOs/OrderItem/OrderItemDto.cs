using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.Business.DTOs.OrderItem
{
    public class OrderItemDto
    {
        public long OrderItemId { get; set; }
        public long OrderId { get; set; }
        public long ProductVariantId { get; set; }
        public string ProductName { get; set; } = null!;
        public string Sku { get; set; } = null!;
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal? LineTotal { get; set; }
    }
}
