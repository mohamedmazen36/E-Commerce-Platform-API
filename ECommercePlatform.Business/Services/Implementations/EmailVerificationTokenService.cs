using System.Security.Cryptography;
using System.Text;
using ECommercePlatform.Business.DTOs.Auth;
using ECommercePlatform.Business.Services.Interfaces;
using ECommercePlatform.DataAccess.Entities;
using ECommercePlatform.DataAccess.Repositories.Interfaces;

namespace ECommercePlatform.Business.Services.Implementations
{
    public class EmailVerificationTokenService
        : IEmailVerificationTokenService
    {
        private readonly IUserRepository _userRepository;
        private readonly IEmailVerificationTokenRepository
            _emailVerificationTokenRepository;

        public EmailVerificationTokenService(
            IUserRepository userRepository,
            IEmailVerificationTokenRepository emailVerificationTokenRepository)
        {
            _userRepository = userRepository;
            _emailVerificationTokenRepository =
                emailVerificationTokenRepository;
        }

        // ==================================================
        // Create Email Verification Token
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

            // Already verified
            if (user.IsEmailVerified)
                return null;

            // Generate secure token
            var token = GenerateVerificationToken();

            var emailVerificationToken =
                new EmailVerificationToken
                {
                    UserId = user.UserId,
                    TokenHash = HashToken(token),
                    ExpiresAt =
                        DateTime.UtcNow.AddMinutes(30),
                    CreatedAt = DateTime.UtcNow,
                    UsedAt = null
                };

            await _emailVerificationTokenRepository
                .AddAsync(emailVerificationToken);

            return token;
        }

        // ==================================================
        // Verify Email
        // ==================================================

        public async Task<bool> VerifyEmailAsync(
            VerifyEmailRequestDto dto)
        {
            if (dto == null ||
                string.IsNullOrWhiteSpace(dto.Token))
                return false;

            var tokenHash = HashToken(dto.Token);

            var emailVerificationToken =
                await _emailVerificationTokenRepository
                    .GetByTokenHashAsync(tokenHash);

            if (emailVerificationToken == null)
                return false;

            // Token expired
            if (emailVerificationToken.ExpiresAt <=
                DateTime.UtcNow)
                return false;

            // Token already used
            if (emailVerificationToken.UsedAt.HasValue)
                return false;

            var user =
                await _userRepository.GetByIdAsync(
                    emailVerificationToken.UserId);

            if (user == null)
                return false;

            if (!user.IsActive)
                return false;

            // Verify email
            user.IsEmailVerified = true;
            user.UpdatedAt = DateTime.UtcNow;

            await _userRepository.UpdateAsync(user);

            // Mark token as used
            emailVerificationToken.UsedAt =
                DateTime.UtcNow;

            await _emailVerificationTokenRepository
                .UpdateAsync(emailVerificationToken);

            return true;
        }

        // ==================================================
        // Generate Secure Verification Token
        // ==================================================

        private static string GenerateVerificationToken()
        {
            var randomBytes =
                RandomNumberGenerator.GetBytes(64);

            return Convert.ToBase64String(randomBytes);
        }

        // ==================================================
        // Hash Verification Token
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