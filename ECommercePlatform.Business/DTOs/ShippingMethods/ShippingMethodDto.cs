using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.Business.DTOs.ShippingMethods
{
    public class ShippingMethodDto
    {
        public int ShippingMethodId { get; set; }

        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public decimal Cost { get; set; }

        public int? EstimatedMinDays { get; set; }

        public int? EstimatedMaxDays { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
