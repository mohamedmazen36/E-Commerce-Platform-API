using System.Text.Json;
using ECommercePlatform.Business.DTOs.Roles;
using ECommercePlatform.Business.Services.Interfaces;
using ECommercePlatform.DataAccess.Entities;
using ECommercePlatform.DataAccess.Repositories.Interfaces;

namespace ECommercePlatform.Business.Services.Implementations
{
    public class RoleService : IRoleService
    {
        private readonly IRoleRepository _roleRepository;
        private readonly IAuditLogService _auditLogService;

        public RoleService(
            IRoleRepository roleRepository,
            IAuditLogService auditLogService)
        {
            _roleRepository = roleRepository;
            _auditLogService = auditLogService;
        }

        public async Task<List<RoleDto>> GetAllAsync()
        {
            var roles = await _roleRepository.GetAllAsync();

            return roles.Select(role => new RoleDto
            {
                RoleId = role.RoleId,
                Name = role.Name,
                Description = role.Description,
                CreatedAt = role.CreatedAt
            }).ToList();
        }

        public async Task<RoleDto?> GetByIdAsync(int id)
        {
            if (id <= 0)
                return null;

            var role = await _roleRepository.GetByIdAsync(id);

            if (role == null)
                return null;

            return new RoleDto
            {
                RoleId = role.RoleId,
                Name = role.Name,
                Description = role.Description,
                CreatedAt = role.CreatedAt
            };
        }

        public async Task<RoleDto?> CreateAsync(RoleRequestDto dto)
        {
            if (dto == null)
                return null;

            var role = new Role
            {
                Name = dto.Name,
                Description = dto.Description,
                CreatedAt = DateTime.UtcNow
            };

            await _roleRepository.AddAsync(role);

            // Audit Log: Create
            await _auditLogService.LogAsync(
                userId: null,
                action: "Create",
                entityName: "Role",
                entityId: role.RoleId,
                oldValues: null,
                newValues: JsonSerializer.Serialize(new
                {
                    role.Name,
                    role.Description
                })
            );

            return new RoleDto
            {
                RoleId = role.RoleId,
                Name = role.Name,
                Description = role.Description,
                CreatedAt = role.CreatedAt
            };
        }

        public async Task<RoleDto?> UpdateAsync(int id, RoleRequestDto dto)
        {
            if (id <= 0 || dto == null)
                return null;

            var role = await _roleRepository.GetByIdAsync(id);

            if (role == null)
                return null;

            var oldValues = JsonSerializer.Serialize(new
            {
                role.Name,
                role.Description
            });

            role.Name = dto.Name;
            role.Description = dto.Description;

            var success = await _roleRepository.UpdateAsync(role);
            if (!success)
                return null;

            // Audit Log: Update
            await _auditLogService.LogAsync(
                userId: null,
                action: "Update",
                entityName: "Role",
                entityId: role.RoleId,
                oldValues: oldValues,
                newValues: JsonSerializer.Serialize(new
                {
                    role.Name,
                    role.Description
                })
            );

            return new RoleDto
            {
                RoleId = role.RoleId,
                Name = role.Name,
                Description = role.Description,
                CreatedAt = role.CreatedAt
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            if (id <= 0)
                return false;

            var role = await _roleRepository.GetByIdAsync(id);

            if (role == null)
                return false;

            var oldValues = JsonSerializer.Serialize(new
            {
                role.Name,
                role.Description
            });

            var success = await _roleRepository.DeleteAsync(id);
            if (!success)
                return false;

            // Audit Log: Delete
            await _auditLogService.LogAsync(
                userId: null,
                action: "Delete",
                entityName: "Role",
                entityId: role.RoleId,
                oldValues: oldValues,
                newValues: null
            );

            return true;
        }
    }
}