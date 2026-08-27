using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.Business.DTOs.Payments
{
    public class UpdatePaymentStatusDto
    {
        public byte Status { get; set; }
        public DateTime? CompletedAt { get; set; }
    }
}
