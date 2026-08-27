using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.Business.DTOs.ProductVariantAttribute
{
    public class ProductVariantAttributeRequestDto
    {
        public long ProductVariantId { get; set; }
        public int AttributeValueId { get; set; }
    }
}
