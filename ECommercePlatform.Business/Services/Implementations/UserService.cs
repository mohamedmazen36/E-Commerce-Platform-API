using ECommercePlatform.Business.DTOs.User;
using ECommercePlatform.Business.Services.Interfaces;
using ECommercePlatform.DataAccess.Entities;
using ECommercePlatform.DataAccess.Repositories.Interfaces;
using System.Text.Json;

namespace ECommercePlatform.Business.Services.Implementations
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IAuditLogService _auditLogService;
        private readonly IUserRoleRepository _userRoleRepository;
        private readonly IJwtService _jwtService;

        public UserService(
            IUserRepository userRepository,
            IAuditLogService auditLogService,
            IUserRoleRepository userRoleRepository,
            IJwtService jwtService)
        {
            _userRepository = userRepository;
            _auditLogService = auditLogService;
            _userRoleRepository = userRoleRepository;
            _jwtService = jwtService;
        }

        // ==================================================
        // Get All Users
        // ==================================================

        public async Task<List<UserDto>> GetAllAsync()
        {
            var users = await _userRepository.GetAllAsync();

            return users.Select(user => new UserDto
            {
                Id = user.UserId,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                IsEmailVerified = user.IsEmailVerified,
                IsActive = user.IsActive,
                CreatedAt = user.CreatedAt,
                UpdatedAt = user.UpdatedAt
            }).ToList();
        }

        // ==================================================
        // Get User By Id
        // ==================================================

        public async Task<UserDto?> GetByIdAsync(long id)
        {
            if (id <= 0)
                return null;

            var user = await _userRepository.GetByIdAsync(id);

            if (user == null)
                return null;

            return new UserDto
            {
                Id = user.UserId,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                IsEmailVerified = user.IsEmailVerified,
                IsActive = user.IsActive,
                CreatedAt = user.CreatedAt,
                UpdatedAt = user.UpdatedAt
            };
        }

        // ==================================================
        // Create User
        // ==================================================

        public async Task<UserDto> CreateAsync(UserRequestDto dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            var user = new User
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                PhoneNumber = dto.PhoneNumber,
                IsEmailVerified = dto.IsEmailVerified,
                IsActive = dto.IsActive,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = null
            };

            await _userRepository.AddAsync(user);

            // Audit Log: Create
            await _auditLogService.LogAsync(
                userId: null,
                action: "Create",
                entityName: "User",
                entityId: user.UserId,
                oldValues: null,
                newValues: JsonSerializer.Serialize(new
                {
                    user.FirstName,
                    user.LastName,
                    user.Email,
                    user.PhoneNumber,
                    user.IsEmailVerified,
                    user.IsActive
                })
            );

            return new UserDto
            {
                Id = user.UserId,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                IsEmailVerified = user.IsEmailVerified,
                IsActive = user.IsActive,
                CreatedAt = user.CreatedAt,
                UpdatedAt = user.UpdatedAt
            };
        }

        // ==================================================
        // Login
        // Email + Password -> JWT Token
        // ==================================================

        public async Task<string?> LoginAsync(LoginRequestDto dto)
        {
            if (dto == null)
                return null;

            if (string.IsNullOrWhiteSpace(dto.Email) ||
                string.IsNullOrWhiteSpace(dto.Password))
                return null;

            // Get User By Email
            var user = await _userRepository.GetByEmailAsync(dto.Email);

            if (user == null)
                return null;

            // Check User Is Active
            if (!user.IsActive)
                return null;

            // Verify Password
            var passwordValid = BCrypt.Net.BCrypt.Verify(
                dto.Password,
                user.PasswordHash);

            if (!passwordValid)
                return null;

            // Get User Roles
            var userRoles =
                await _userRoleRepository.GetByUserIdAsync(user.UserId);

            var roles = userRoles
                .Where(ur => ur.Role != null)
                .Select(ur => ur.Role!.Name)
                .ToList();

            // Generate JWT Token
            var token = _jwtService.GenerateToken(
                user.UserId,
                user.Email,
                roles);

            return token;
        }

        // ==================================================
        // Update User
        // ==================================================

        public async Task<UserDto?> UpdateAsync(
            long id,
            UserRequestDto dto)
        {
            if (id <= 0 || dto == null)
                return null;

            var user = await _userRepository.GetByIdAsync(id);

            if (user == null)
                return null;

            // Save old values
            var oldValues = JsonSerializer.Serialize(new
            {
                user.FirstName,
                user.LastName,
                user.Email,
                user.PhoneNumber,
                user.IsEmailVerified,
                user.IsActive
            });

            user.FirstName = dto.FirstName;
            user.LastName = dto.LastName;
            user.Email = dto.Email;
            user.PhoneNumber = dto.PhoneNumber;
            user.IsEmailVerified = dto.IsEmailVerified;
            user.IsActive = dto.IsActive;

            // Update Password only if provided
            if (!string.IsNullOrWhiteSpace(dto.Password))
            {
                user.PasswordHash =
                    BCrypt.Net.BCrypt.HashPassword(dto.Password);
            }

            user.UpdatedAt = DateTime.UtcNow;

            await _userRepository.UpdateAsync(user);

            // Audit Log: Update
            await _auditLogService.LogAsync(
                userId: null,
                action: "Update",
                entityName: "User",
                entityId: user.UserId,
                oldValues: oldValues,
                newValues: JsonSerializer.Serialize(new
                {
                    user.FirstName,
                    user.LastName,
                    user.Email,
                    user.PhoneNumber,
                    user.IsEmailVerified,
                    user.IsActive
                })
            );

            return new UserDto
            {
                Id = user.UserId,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                IsEmailVerified = user.IsEmailVerified,
                IsActive = user.IsActive,
                CreatedAt = user.CreatedAt,
                UpdatedAt = user.UpdatedAt
            };
        }

        // ==================================================
        // Delete User
        // ==================================================

        public async Task<bool> DeleteAsync(long id)
        {
            if (id <= 0)
                return false;

            var user = await _userRepository.GetByIdAsync(id);

            if (user == null)
                return false;

            var oldValues = JsonSerializer.Serialize(new
            {
                user.FirstName,
                user.LastName,
                user.Email,
                user.PhoneNumber,
                user.IsEmailVerified,
                user.IsActive
            });

            await _userRepository.DeleteAsync(user);

            // Audit Log: Delete
            await _auditLogService.LogAsync(
                userId: null,
                action: "Delete",
                entityName: "User",
                entityId: user.UserId,
                oldValues: oldValues,
                newValues: null
            );

            return true;
        }
    }
}