using ECommercePlatform.Business.DTOs.UserRoles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.Business.Services.Interfaces
{
    public interface IUserRoleService
    {
        Task<List<UserRoleDto>> GetAllAsync();

        Task<List<UserRoleDto>> GetByUserIdAsync(long userId);

        Task<UserRoleDto?> AssignRoleAsync(AssignUserRoleDto dto);

        Task<bool> RemoveRoleAsync(long userId, int roleId);
    }
}
