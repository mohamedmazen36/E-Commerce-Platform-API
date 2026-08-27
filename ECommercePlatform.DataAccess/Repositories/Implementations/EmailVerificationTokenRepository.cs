using ECommercePlatform.DataAccess.Context;
using ECommercePlatform.DataAccess.Entities;
using ECommercePlatform.DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommercePlatform.DataAccess.Repositories.Implementations
{
    public class EmailVerificationTokenRepository
        : IEmailVerificationTokenRepository
    {
        private readonly ECommercePlatformDbContext _context;

        public EmailVerificationTokenRepository(
            ECommercePlatformDbContext context)
        {
            _context = context;
        }

        // ==================================================
        // Get Email Verification Token By Hash
        // ==================================================

        public async Task<EmailVerificationToken?> GetByTokenHashAsync(
            string tokenHash)
        {
            if (string.IsNullOrWhiteSpace(tokenHash))
                return null;

            return await _context.EmailVerificationTokens
                .FirstOrDefaultAsync(
                    evt => evt.TokenHash == tokenHash);
        }

        // ==================================================
        // Get Email Verification Token By Id
        // ==================================================

        public async Task<EmailVerificationToken?> GetByIdAsync(
            long id)
        {
            if (id <= 0)
                return null;

            return await _context.EmailVerificationTokens
                .FindAsync(id);
        }

        // ==================================================
        // Add Email Verification Token
        // ==================================================

        public async Task AddAsync(
            EmailVerificationToken emailVerificationToken)
        {
            if (emailVerificationToken == null)
                return;

            await _context.EmailVerificationTokens
                .AddAsync(emailVerificationToken);

            await _context.SaveChangesAsync();
        }

        // ==================================================
        // Update Email Verification Token
        // ==================================================

        public async Task UpdateAsync(
            EmailVerificationToken emailVerificationToken)
        {
            if (emailVerificationToken == null)
                return;

            _context.EmailVerificationTokens
                .Update(emailVerificationToken);

            await _context.SaveChangesAsync();
        }
    }
}