using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.Business.DTOs.Roles
{
    public class RoleRequestDto
    {
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }
    }
}
