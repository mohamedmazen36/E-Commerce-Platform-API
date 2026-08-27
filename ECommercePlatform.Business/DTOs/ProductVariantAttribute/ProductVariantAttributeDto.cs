using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.Business.DTOs.ProductVariantAttribute
{
    public class ProductVariantAttributeDto
    {
        public long ProductVariantId { get; set; }
        public int AttributeValueId { get; set; }
        public string? AttributeName { get; set; }
        public string? Value { get; set; }
    }
}
