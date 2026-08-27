using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.Business.DTOs.Orders
{
    public class CreateOrderDto
    {
        public long UserId { get; set; }
        public string OrderNumber { get; set; } = string.Empty;
        public byte Status { get; set; }
        public decimal Subtotal { get; set; }
        public decimal DiscountAmount { get; set; } = 0;
        public decimal ShippingAmount { get; set; } = 0;
        public decimal TaxAmount { get; set; } = 0;
        public string CurrencyCode { get; set; } = "EGP";
        public string? Notes { get; set; }
    }
}
