using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.Business.DTOs.Notifications
{
    public class NotificationRequestDto
    {
        public long UserId { get; set; }

        public byte Type { get; set; }

        public string Title { get; set; } = null!;

        public string Message { get; set; } = null!;

        public string? RelatedEntityType { get; set; }

        public long? RelatedEntityId { get; set; }
    }
}
