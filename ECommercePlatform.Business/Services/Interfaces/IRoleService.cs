using ECommercePlatform.Business.DTOs.Roles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.Business.Services.Interfaces
{
    public interface IRoleService
    {
        Task<List<RoleDto>> GetAllAsync();

        Task<RoleDto?> GetByIdAsync(int id);

        Task<RoleDto?> CreateAsync(RoleRequestDto dto);

        Task<RoleDto?> UpdateAsync(int id, RoleRequestDto dto);

        Task<bool> DeleteAsync(int id);
    }
}
