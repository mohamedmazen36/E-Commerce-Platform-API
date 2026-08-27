using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.Business.DTOs.InventoryTransactions
{
    public class InventoryTransactionRequestDto
    {
        public long InventoryId { get; set; }

        public byte TransactionType { get; set; }

        public int Quantity { get; set; }

        public string? ReferenceType { get; set; }

        public long? ReferenceId { get; set; }

        public string? Notes { get; set; }

        public long? CreatedByUserId { get; set; }
    }
}
