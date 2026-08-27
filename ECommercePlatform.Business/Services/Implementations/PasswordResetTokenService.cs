using System.Security.Cryptography;
using System.Text;
using ECommercePlatform.Business.DTOs.Auth;
using ECommercePlatform.Business.Services.Interfaces;
using ECommercePlatform.DataAccess.Entities;
using ECommercePlatform.DataAccess.Repositories.Interfaces;

namespace ECommercePlatform.Business.Services.Implementations
{
    public class PasswordResetTokenService : IPasswordResetTokenService
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordResetTokenRepository _passwordResetTokenRepository;

        public PasswordResetTokenService(
            IUserRepository userRepository,
            IPasswordResetTokenRepository passwordResetTokenRepository)
        {
            _userRepository = userRepository;
            _passwordResetTokenRepository = passwordResetTokenRepository;
        }

        // ==================================================
        // Create Password Reset Token
        // ==================================================

        public async Task<string?> CreateAsync(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return null;

            var user =
                await _userRepository.GetByEmailAsync(email);

            if (user == null)
                return null;

            if (!user.IsActive)
                return null;

            // Generate secure token
            var token = GenerateResetToken();

            var passwordResetToken = new PasswordResetToken
            {
                UserId = user.UserId,
                TokenHash = HashToken(token),
                ExpiresAt = DateTime.UtcNow.AddMinutes(15),
                CreatedAt = DateTime.UtcNow,
                UsedAt = null
            };

            await _passwordResetTokenRepository
                .AddAsync(passwordResetToken);

            return token;
        }

        // ==================================================
        // Reset Password
        // ==================================================

        public async Task<bool> ResetPasswordAsync(
            ResetPasswordRequestDto dto)
        {
            if (dto == null)
                return false;

            if (string.IsNullOrWhiteSpace(dto.Token) ||
                string.IsNullOrWhiteSpace(dto.NewPassword))
                return false;

            var tokenHash = HashToken(dto.Token);

            var passwordResetToken =
                await _passwordResetTokenRepository
                    .GetByTokenHashAsync(tokenHash);

            if (passwordResetToken == null)
                return false;

            // Token expired
            if (passwordResetToken.ExpiresAt <= DateTime.UtcNow)
                return false;

            // Token already used
            if (passwordResetToken.UsedAt.HasValue)
                return false;

            var user =
                await _userRepository.GetByIdAsync(
                    passwordResetToken.UserId);

            if (user == null)
                return false;

            if (!user.IsActive)
                return false;

            // Hash new password
            user.PasswordHash =
                BCrypt.Net.BCrypt.HashPassword(
                    dto.NewPassword);

            user.UpdatedAt = DateTime.UtcNow;

            await _userRepository.UpdateAsync(user);

            // Mark reset token as used
            passwordResetToken.UsedAt = DateTime.UtcNow;

            await _passwordResetTokenRepository
                .UpdateAsync(passwordResetToken);

            return true;
        }

        // ==================================================
        // Generate Secure Reset Token
        // ==================================================

        private static string GenerateResetToken()
        {
            var randomBytes =
                RandomNumberGenerator.GetBytes(64);

            return Convert.ToBase64String(randomBytes);
        }

        // ==================================================
        // Hash Reset Token
        // ==================================================

        private static string HashToken(string token)
        {
            var tokenBytes =
                Encoding.UTF8.GetBytes(token);

            var hashBytes =
                SHA256.HashData(tokenBytes);

            return Convert.ToHexString(hashBytes);
        }
    }
}