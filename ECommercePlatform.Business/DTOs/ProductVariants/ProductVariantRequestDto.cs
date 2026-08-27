using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.Business.DTOs.ProductVariants
{
    public class ProductVariantRequestDto
    {
        public long ProductId { get; set; }
        public string SKU { get; set; } = null!;
        public string? Barcode { get; set; }
        public decimal Price { get; set; }
        public decimal? CompareAtPrice { get; set; }
        public decimal? Weight { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
