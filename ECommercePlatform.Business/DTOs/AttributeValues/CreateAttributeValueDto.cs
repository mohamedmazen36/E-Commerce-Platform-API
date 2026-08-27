using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.Business.DTOs.AttributeValues
{
    public class CreateAttributeValueDto
    {
        public int AttributeId { get; set; }
        public string Value { get; set; } = string.Empty;
    }
}
