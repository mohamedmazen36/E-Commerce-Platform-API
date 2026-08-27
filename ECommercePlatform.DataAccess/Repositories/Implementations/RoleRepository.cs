using ECommercePlatform.DataAccess.Context;
using ECommercePlatform.DataAccess.Entities;
using ECommercePlatform.DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommercePlatform.DataAccess.Repositories.Implementations
{
    public class RoleRepository : IRoleRepository
    {
        private readonly ECommercePlatformDbContext _context;

        public RoleRepository(ECommercePlatformDbContext context)
        {
            _context = context;
        }

        public async Task<List<Role>> GetAllAsync()
        {
            return await _context.Roles
                .AsNoTracking()
                .OrderBy(r => r.RoleId)
                .ToListAsync();
        }

        public async Task<Role?> GetByIdAsync(int id)
        {
            if (id <= 0)
                return null;

            return await _context.Roles.FindAsync(id);
        }

        public async Task AddAsync(Role role)
        {
            if (role == null)
                return;

            await _context.Roles.AddAsync(role);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> UpdateAsync(Role role)
        {
            if (role == null)
                return false;

            _context.Roles.Update(role);
            var rowsAffected = await _context.SaveChangesAsync();
            return rowsAffected > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            if (id <= 0)
                return false;

            var role = await _context.Roles.FindAsync(id);
            if (role == null)
                return false;

            _context.Roles.Remove(role);
            var rowsAffected = await _context.SaveChangesAsync();
            return rowsAffected > 0;
        }
    }
}