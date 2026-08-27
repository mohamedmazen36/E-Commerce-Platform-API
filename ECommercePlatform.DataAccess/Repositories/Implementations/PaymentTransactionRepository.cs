using ECommercePlatform.DataAccess.Context;
using ECommercePlatform.DataAccess.Entities;
using ECommercePlatform.DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommercePlatform.DataAccess.Repositories.Implementations
{
    public class PaymentTransactionRepository : IPaymentTransactionRepository
    {
        private readonly ECommercePlatformDbContext _context;

        public PaymentTransactionRepository(ECommercePlatformDbContext context)
        {
            _context = context;
        }

        public async Task<List<PaymentTransaction>> GetAllAsync()
        {
            return await _context.PaymentTransactions
                .AsNoTracking()
                .OrderByDescending(pt => pt.CreatedAt)
                .ToListAsync();
        }

        public async Task<PaymentTransaction?> GetByIdAsync(long id)
        {
            if (id <= 0)
                return null;

            return await _context.PaymentTransactions.FindAsync(id);
        }

        public async Task<List<PaymentTransaction>> GetByPaymentIdAsync(long paymentId)
        {
            if (paymentId <= 0)
                return new List<PaymentTransaction>();

            return await _context.PaymentTransactions
                .AsNoTracking()
                .Where(pt => pt.PaymentId == paymentId)
                .OrderByDescending(pt => pt.CreatedAt)
                .ToListAsync();
        }

        public async Task AddAsync(PaymentTransaction transaction)
        {
            if (transaction == null)
                return;

            await _context.PaymentTransactions.AddAsync(transaction);
            await _context.SaveChangesAsync();
        }
    }
}