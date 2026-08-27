using ECommercePlatform.Business.DTOs.Auth;
using ECommercePlatform.Business.DTOs.User;
using ECommercePlatform.Business.Services.Interfaces;
using ECommercePlatform.DataAccess.Entities;
using ECommercePlatform.DataAccess.Repositories.Interfaces;

namespace ECommercePlatform.Business.Services.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IUserRoleRepository _userRoleRepository;
        private readonly IJwtService _jwtService;
        private readonly IRefreshTokenService _refreshTokenService;
        private readonly IPasswordResetTokenService _passwordResetTokenService;
        private readonly IEmailVerificationTokenService _emailVerificationTokenService;

        public AuthService(
            IUserRepository userRepository,
            IUserRoleRepository userRoleRepository,
            IJwtService jwtService,
            IRefreshTokenService refreshTokenService,
            IPasswordResetTokenService passwordResetTokenService,
            IEmailVerificationTokenService emailVerificationTokenService)
        {
            _userRepository = userRepository;
            _userRoleRepository = userRoleRepository;
            _jwtService = jwtService;
            _refreshTokenService = refreshTokenService;
            _passwordResetTokenService = passwordResetTokenService;
            _emailVerificationTokenService = emailVerificationTokenService;
        }

        // ==================================================
        // Login
        // ==================================================

        public async Task<LoginResponseDto?> LoginAsync(
            LoginRequestDto dto)
        {
            if (dto == null)
                return null;

            if (string.IsNullOrWhiteSpace(dto.Email) ||
                string.IsNullOrWhiteSpace(dto.Password))
                return null;

            var user =
                await _userRepository.GetByEmailAsync(dto.Email);

            if (user == null)
                return null;

            if (!user.IsActive)
                return null;

            var passwordValid =
                BCrypt.Net.BCrypt.Verify(
                    dto.Password,
                    user.PasswordHash);

            if (!passwordValid)
                return null;

            var userRoles =
                await _userRoleRepository.GetByUserIdAsync(
                    user.UserId);

            var roles = userRoles
                .Where(ur => ur.Role != null)
                .Select(ur => ur.Role!.Name)
                .ToList();

            var token =
                _jwtService.GenerateToken(
                    user.UserId,
                    user.Email,
                    roles);

            return new LoginResponseDto
            {
                Token = token
            };
        }

        // ==================================================
        // Register
        // ==================================================

        public async Task<UserDto?> RegisterAsync(
            RegisterRequestDto dto)
        {
            if (dto == null)
                return null;

            if (string.IsNullOrWhiteSpace(dto.FirstName) ||
                string.IsNullOrWhiteSpace(dto.LastName) ||
                string.IsNullOrWhiteSpace(dto.Email) ||
                string.IsNullOrWhiteSpace(dto.Password))
                return null;

            // Check Email
            var existingUser =
                await _userRepository.GetByEmailAsync(dto.Email);

            if (existingUser != null)
                return null;

            // Create User
            var user = new User
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                PasswordHash =
                    BCrypt.Net.BCrypt.HashPassword(dto.Password),
                PhoneNumber = dto.PhoneNumber,

                IsActive = true,
                IsEmailVerified = false,

                CreatedAt = DateTime.UtcNow,
                UpdatedAt = null
            };

            await _userRepository.AddAsync(user);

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
        // Refresh Token
        // ==================================================

        public async Task<RefreshTokenResponseDto?> RefreshTokenAsync(
            RefreshTokenRequestDto dto)
        {
            if (dto == null ||
                string.IsNullOrWhiteSpace(dto.RefreshToken))
                return null;

            var isValid =
                await _refreshTokenService.ValidateAsync(
                    dto.RefreshToken);

            if (!isValid)
                return null;

            var userId =
                await _refreshTokenService.GetUserIdByTokenAsync(
                    dto.RefreshToken);

            if (!userId.HasValue)
                return null;

            var user =
                await _userRepository.GetByIdAsync(
                    userId.Value);

            if (user == null)
                return null;

            if (!user.IsActive)
                return null;

            var userRoles =
                await _userRoleRepository.GetByUserIdAsync(
                    user.UserId);

            var roles = userRoles
                .Where(ur => ur.Role != null)
                .Select(ur => ur.Role!.Name)
                .ToList();

            var newAccessToken =
                _jwtService.GenerateToken(
                    user.UserId,
                    user.Email,
                    roles);

            var newRefreshToken =
                await _refreshTokenService.RotateAsync(
                    dto.RefreshToken,
                    user.UserId);

            if (newRefreshToken == null)
                return null;

            return new RefreshTokenResponseDto
            {
                AccessToken = newAccessToken,
                RefreshToken = newRefreshToken
            };
        }

        // ==================================================
        // Revoke Refresh Token
        // ==================================================

        public async Task<bool> RevokeRefreshTokenAsync(
            RefreshTokenRequestDto dto)
        {
            if (dto == null ||
                string.IsNullOrWhiteSpace(dto.RefreshToken))
                return false;

            return await _refreshTokenService.RevokeAsync(
                dto.RefreshToken);
        }

        // ==================================================
        // Forgot Password
        // ==================================================

        public async Task<bool> ForgotPasswordAsync(
            string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            var token =
                await _passwordResetTokenService
                    .CreateAsync(email);

            return token != null;
        }

        // ==================================================
        // Reset Password
        // ==================================================

        public async Task<bool> ResetPasswordAsync(
            ResetPasswordRequestDto dto)
        {
            if (dto == null)
                return false;

            return await _passwordResetTokenService
                .ResetPasswordAsync(dto);
        }

        // ==================================================
        // Send Email Verification
        // ==================================================

        public async Task<bool> SendEmailVerificationAsync(
            string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            var token =
                await _emailVerificationTokenService
                    .CreateAsync(email);

            return token != null;
        }

        // ==================================================
        // Verify Email
        // ==================================================

        public async Task<bool> VerifyEmailAsync(
            VerifyEmailRequestDto dto)
        {
            if (dto == null)
                return false;

            return await _emailVerificationTokenService
                .VerifyEmailAsync(dto);
        }
    }
}