using ECommercePlatform.DataAccess.Context;
using ECommercePlatform.DataAccess.Entities;
using ECommercePlatform.DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommercePlatform.DataAccess.Repositories.Implementations
{
    public class RefundRepository : IRefundRepository
    {
        private readonly ECommercePlatformDbContext _context;

        public RefundRepository(ECommercePlatformDbContext context)
        {
            _context = context;
        }

        public async Task<List<Refund>> GetAllAsync()
        {
            return await _context.Refunds
                .AsNoTracking()
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        public async Task<Refund?> GetByIdAsync(long id)
        {
            if (id <= 0)
                return null;

            return await _context.Refunds.FindAsync(id);
        }

        public async Task<List<Refund>> GetByPaymentIdAsync(long paymentId)
        {
            if (paymentId <= 0)
                return new List<Refund>();

            return await _context.Refunds
                .AsNoTracking()
                .Where(r => r.PaymentId == paymentId)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        public async Task AddAsync(Refund refund)
        {
            if (refund == null)
                return;

            await _context.Refunds.AddAsync(refund);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Refund refund)
        {
            if (refund == null)
                return;

            _context.Refunds.Update(refund);
            await _context.SaveChangesAsync();
        }
    }
}