using System.Security.Cryptography;
using System.Text;
using ECommercePlatform.Business.Services.Interfaces;
using ECommercePlatform.DataAccess.Entities;
using ECommercePlatform.DataAccess.Repositories.Interfaces;

namespace ECommercePlatform.Business.Services.Implementations
{
    public class RefreshTokenService : IRefreshTokenService
    {
        private readonly IRefreshTokenRepository _refreshTokenRepository;

        public RefreshTokenService(
            IRefreshTokenRepository refreshTokenRepository)
        {
            _refreshTokenRepository = refreshTokenRepository;
        }

        // ==================================================
        // Create Refresh Token
        // ==================================================

        public async Task<string> CreateAsync(long userId)
        {
            if (userId <= 0)
                throw new ArgumentException("Invalid user id.");

            var token = GenerateRefreshToken();

            var refreshToken = new RefreshToken
            {
                UserId = userId,
                TokenHash = HashToken(token),
                ExpiresAt = DateTime.UtcNow.AddDays(7),
                CreatedAt = DateTime.UtcNow,
                RevokedAt = null,
                ReplacedByTokenId = null
            };

            await _refreshTokenRepository.AddAsync(refreshToken);

            return token;
        }

        // ==================================================
        // Get User Id By Refresh Token
        // ==================================================

        public async Task<long?> GetUserIdByTokenAsync(string token)
        {
            if (string.IsNullOrWhiteSpace(token))
                return null;

            var tokenHash = HashToken(token);

            var refreshToken =
                await _refreshTokenRepository
                    .GetByTokenHashAsync(tokenHash);

            if (refreshToken == null)
                return null;

            return refreshToken.UserId;
        }

        // ==================================================
        // Validate Refresh Token
        // ==================================================

        public async Task<bool> ValidateAsync(string token)
        {
            if (string.IsNullOrWhiteSpace(token))
                return false;

            var tokenHash = HashToken(token);

            var refreshToken =
                await _refreshTokenRepository
                    .GetByTokenHashAsync(tokenHash);

            if (refreshToken == null)
                return false;

            // Token expired
            if (refreshToken.ExpiresAt <= DateTime.UtcNow)
                return false;

            // Token revoked
            if (refreshToken.RevokedAt.HasValue)
                return false;

            return true;
        }

        // ==================================================
        // Rotate Refresh Token
        // ==================================================

        public async Task<string?> RotateAsync(
            string oldToken,
            long userId)
        {
            if (string.IsNullOrWhiteSpace(oldToken))
                return null;

            if (userId <= 0)
                return null;

            var oldTokenHash = HashToken(oldToken);

            var oldRefreshToken =
                await _refreshTokenRepository
                    .GetByTokenHashAsync(oldTokenHash);

            if (oldRefreshToken == null)
                return null;

            // Make sure the token belongs to the user
            if (oldRefreshToken.UserId != userId)
                return null;

            // Token expired
            if (oldRefreshToken.ExpiresAt <= DateTime.UtcNow)
                return null;

            // Token already revoked
            if (oldRefreshToken.RevokedAt.HasValue)
                return null;

            // Generate new refresh token
            var newToken = GenerateRefreshToken();

            var newRefreshToken = new RefreshToken
            {
                UserId = userId,
                TokenHash = HashToken(newToken),
                ExpiresAt = DateTime.UtcNow.AddDays(7),
                CreatedAt = DateTime.UtcNow,
                RevokedAt = null,
                ReplacedByTokenId = null
            };

            // Save new token
            await _refreshTokenRepository.AddAsync(newRefreshToken);

            // Revoke old token
            oldRefreshToken.RevokedAt = DateTime.UtcNow;

            // Link old token to new token
            oldRefreshToken.ReplacedByTokenId =
                newRefreshToken.RefreshTokenId;

            await _refreshTokenRepository.UpdateAsync(
                oldRefreshToken);

            return newToken;
        }

        // ==================================================
        // Revoke Refresh Token
        // ==================================================

        public async Task<bool> RevokeAsync(string token)
        {
            if (string.IsNullOrWhiteSpace(token))
                return false;

            var tokenHash = HashToken(token);

            var refreshToken =
                await _refreshTokenRepository
                    .GetByTokenHashAsync(tokenHash);

            if (refreshToken == null)
                return false;

            // Already revoked
            if (refreshToken.RevokedAt.HasValue)
                return false;

            refreshToken.RevokedAt = DateTime.UtcNow;

            await _refreshTokenRepository.UpdateAsync(
                refreshToken);

            return true;
        }

        // ==================================================
        // Generate Secure Refresh Token
        // ==================================================

        private static string GenerateRefreshToken()
        {
            var randomBytes = RandomNumberGenerator.GetBytes(64);

            return Convert.ToBase64String(randomBytes);
        }

        // ==================================================
        // Hash Refresh Token
        // ==================================================

        private static string HashToken(string token)
        {
            var tokenBytes = Encoding.UTF8.GetBytes(token);

            var hashBytes = SHA256.HashData(tokenBytes);

            return Convert.ToHexString(hashBytes);
        }
    }
}