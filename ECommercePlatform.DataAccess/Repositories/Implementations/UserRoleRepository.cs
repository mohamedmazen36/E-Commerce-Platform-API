using ECommercePlatform.DataAccess.Context;
using ECommercePlatform.DataAccess.Entities;
using ECommercePlatform.DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommercePlatform.DataAccess.Repositories.Implementations
{
    public class UserRoleRepository : IUserRoleRepository
    {
        private readonly ECommercePlatformDbContext _context;

        public UserRoleRepository(ECommercePlatformDbContext context)
        {
            _context = context;
        }

        public async Task<List<UserRole>> GetAllAsync()
        {
            return await _context.UserRoles
                .AsNoTracking()
                .Include(ur => ur.User)
                .Include(ur => ur.Role)
                .ToListAsync();
        }

        public async Task<List<UserRole>> GetByUserIdAsync(long userId)
        {
            if (userId <= 0)
                return new List<UserRole>();

            return await _context.UserRoles
                .AsNoTracking()
                .Include(ur => ur.Role)
                .Where(ur => ur.UserId == userId)
                .ToListAsync();
        }

        public async Task<UserRole?> GetByIdsAsync(long userId, int roleId)
        {
            if (userId <= 0 || roleId <= 0)
                return null;

            return await _context.UserRoles.FindAsync(userId, roleId);
        }

        public async Task AddAsync(UserRole userRole)
        {
            if (userRole == null)
                return;

            await _context.UserRoles.AddAsync(userRole);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> DeleteAsync(long userId, int roleId)
        {
            if (userId <= 0 || roleId <= 0)
                return false;

            var userRole = await _context.UserRoles.FindAsync(userId, roleId);
            if (userRole == null)
                return false;

            _context.UserRoles.Remove(userRole);
            var rowsAffected = await _context.SaveChangesAsync();
            return rowsAffected > 0;
        }
    }
}