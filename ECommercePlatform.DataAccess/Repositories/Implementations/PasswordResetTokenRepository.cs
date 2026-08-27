using ECommercePlatform.DataAccess.Context;
using ECommercePlatform.DataAccess.Entities;
using ECommercePlatform.DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommercePlatform.DataAccess.Repositories.Implementations
{
    public class PasswordResetTokenRepository : IPasswordResetTokenRepository
    {
        private readonly ECommercePlatformDbContext _context;

        public PasswordResetTokenRepository(
            ECommercePlatformDbContext context)
        {
            _context = context;
        }

        // ==================================================
        // Get Password Reset Token By Hash
        // ==================================================

        public async Task<PasswordResetToken?> GetByTokenHashAsync(
            string tokenHash)
        {
            if (string.IsNullOrWhiteSpace(tokenHash))
                return null;

            return await _context.PasswordResetTokens
                .FirstOrDefaultAsync(
                    prt => prt.TokenHash == tokenHash);
        }

        // ==================================================
        // Get Password Reset Token By Id
        // ==================================================

        public async Task<PasswordResetToken?> GetByIdAsync(
            long id)
        {
            if (id <= 0)
                return null;

            return await _context.PasswordResetTokens
                .FindAsync(id);
        }

        // ==================================================
        // Add Password Reset Token
        // ==================================================

        public async Task AddAsync(
            PasswordResetToken passwordResetToken)
        {
            if (passwordResetToken == null)
                return;

            await _context.PasswordResetTokens
                .AddAsync(passwordResetToken);

            await _context.SaveChangesAsync();
        }

        // ==================================================
        // Update Password Reset Token
        // ==================================================

        public async Task UpdateAsync(
            PasswordResetToken passwordResetToken)
        {
            if (passwordResetToken == null)
                return;

            _context.PasswordResetTokens
                .Update(passwordResetToken);

            await _context.SaveChangesAsync();
        }
    }
}