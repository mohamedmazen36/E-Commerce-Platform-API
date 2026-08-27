using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.DataAccess.Entities
{
    public class ProductVariantAttribute
    {
        public long ProductVariantId { get; set; }
        public int AttributeValueId { get; set; }

        public virtual ProductVariant ProductVariant { get; set; } = null!;
        public virtual AttributeValue AttributeValue { get; set; } = null!;
    }
}
