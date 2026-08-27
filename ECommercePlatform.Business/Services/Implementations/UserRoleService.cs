using System.Text.Json;
using ECommercePlatform.Business.DTOs.UserRoles;
using ECommercePlatform.Business.Services.Interfaces;
using ECommercePlatform.DataAccess.Entities;
using ECommercePlatform.DataAccess.Repositories.Interfaces;

namespace ECommercePlatform.Business.Services.Implementations
{
    public class UserRoleService : IUserRoleService
    {
        private readonly IUserRoleRepository _userRoleRepository;
        private readonly IAuditLogService _auditLogService;

        public UserRoleService(
            IUserRoleRepository userRoleRepository,
            IAuditLogService auditLogService)
        {
            _userRoleRepository = userRoleRepository;
            _auditLogService = auditLogService;
        }

        public async Task<List<UserRoleDto>> GetAllAsync()
        {
            var userRoles = await _userRoleRepository.GetAllAsync();

            return userRoles.Select(ur => new UserRoleDto
            {
                UserId = ur.UserId,
                UserName = ur.User != null ? $"{ur.User.FirstName} {ur.User.LastName}".Trim() : string.Empty,
                RoleId = ur.RoleId,
                RoleName = ur.Role != null ? ur.Role.Name : string.Empty,
                AssignedAt = ur.AssignedAt
            }).ToList();
        }

        public async Task<List<UserRoleDto>> GetByUserIdAsync(long userId)
        {
            if (userId <= 0)
                return new List<UserRoleDto>();

            var userRoles = await _userRoleRepository.GetByUserIdAsync(userId);

            return userRoles.Select(ur => new UserRoleDto
            {
                UserId = ur.UserId,
                UserName = string.Empty,
                RoleId = ur.RoleId,
                RoleName = ur.Role != null ? ur.Role.Name : string.Empty,
                AssignedAt = ur.AssignedAt
            }).ToList();
        }

        public async Task<UserRoleDto?> AssignRoleAsync(AssignUserRoleDto dto)
        {
            if (dto == null || dto.UserId <= 0 || dto.RoleId <= 0)
                return null;

            var existingUserRole = await _userRoleRepository.GetByIdsAsync(dto.UserId, dto.RoleId);
            if (existingUserRole != null)
                return null;

            var userRole = new UserRole
            {
                UserId = dto.UserId,
                RoleId = dto.RoleId,
                AssignedAt = DateTime.UtcNow
            };

            await _userRoleRepository.AddAsync(userRole);

            await _auditLogService.LogAsync(
                userId: null,
                action: "AssignRole",
                entityName: "UserRole",
                entityId: dto.UserId,
                oldValues: null,
                newValues: JsonSerializer.Serialize(new
                {
                    dto.UserId,
                    dto.RoleId
                })
            );

            return new UserRoleDto
            {
                UserId = userRole.UserId,
                RoleId = userRole.RoleId,
                AssignedAt = userRole.AssignedAt
            };
        }

        public async Task<bool> RemoveRoleAsync(long userId, int roleId)
        {
            if (userId <= 0 || roleId <= 0)
                return false;

            var userRole = await _userRoleRepository.GetByIdsAsync(userId, roleId);
            if (userRole == null)
                return false;

            var oldValues = JsonSerializer.Serialize(new
            {
                userRole.UserId,
                userRole.RoleId
            });

            var success = await _userRoleRepository.DeleteAsync(userId, roleId);
            if (!success)
                return false;

            await _auditLogService.LogAsync(
                userId: null,
                action: "RemoveRole",
                entityName: "UserRole",
                entityId: userId,
                oldValues: oldValues,
                newValues: null
            );

            return true;
        }
    }
}