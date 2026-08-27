using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.Business.DTOs.UserRoles
{
    public class UserRoleDto
    {
        public long UserId { get; set; }

        public string UserName { get; set; } = string.Empty;

        public int RoleId { get; set; }

        public string RoleName { get; set; } = string.Empty;

        public DateTime AssignedAt { get; set; }
    }
}
