using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.Business.DTOs.UserRoles
{
    public class AssignUserRoleDto
    {
        public long UserId { get; set; }

        public int RoleId { get; set; }
    }
}
