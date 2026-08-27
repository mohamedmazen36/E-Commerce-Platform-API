using ECommercePlatform.DataAccess.Context;
using ECommercePlatform.DataAccess.Entities;
using ECommercePlatform.DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommercePlatform.DataAccess.Repositories.Implementations
{
    public class RefreshTokenRepository : IRefreshTokenRepository
    {
        private readonly ECommercePlatformDbContext _context;

        public RefreshTokenRepository(ECommercePlatformDbContext context)
        {
            _context = context;
        }

        // ==================================================
        // Get Refresh Token By Hash
        // ==================================================

        public async Task<RefreshToken?> GetByTokenHashAsync(string tokenHash)
        {
            if (string.IsNullOrWhiteSpace(tokenHash))
                return null;

            return await _context.RefreshTokens
                .FirstOrDefaultAsync(rt => rt.TokenHash == tokenHash);
        }

        // ==================================================
        // Get Refresh Token By Id
        // ==================================================

        public async Task<RefreshToken?> GetByIdAsync(long id)
        {
            if (id <= 0)
                return null;

            return await _context.RefreshTokens
                .FindAsync(id);
        }

        // ==================================================
        // Add Refresh Token
        // ==================================================

        public async Task AddAsync(RefreshToken refreshToken)
        {
            if (refreshToken == null)
                return;

            await _context.RefreshTokens.AddAsync(refreshToken);
            await _context.SaveChangesAsync();
        }

        // ==================================================
        // Update Refresh Token
        // ==================================================

        public async Task UpdateAsync(RefreshToken refreshToken)
        {
            if (refreshToken == null)
                return;

            _context.RefreshTokens.Update(refreshToken);
            await _context.SaveChangesAsync();
        }
    }
}