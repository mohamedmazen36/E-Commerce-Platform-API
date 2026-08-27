using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.Business.DTOs.Inventory
{
    public class InventoryDto
    {
        public long InventoryId { get; set; }
        public long ProductVariantId { get; set; }
        public int WarehouseId { get; set; }
        public int QuantityOnHand { get; set; }
        public int QuantityReserved { get; set; }
        public int AvailableQuantity => QuantityOnHand - QuantityReserved;
        public int ReorderLevel { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
