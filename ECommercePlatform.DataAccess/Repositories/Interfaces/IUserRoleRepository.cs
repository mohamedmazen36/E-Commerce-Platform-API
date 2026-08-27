using ECommercePlatform.DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.DataAccess.Repositories.Interfaces
{
    public interface IUserRoleRepository
    {
        Task<List<UserRole>> GetAllAsync();

        Task<List<UserRole>> GetByUserIdAsync(long userId);

        Task<UserRole?> GetByIdsAsync(long userId, int roleId);

        Task AddAsync(UserRole userRole);

        Task<bool> DeleteAsync(long userId, int roleId);
    }
}
