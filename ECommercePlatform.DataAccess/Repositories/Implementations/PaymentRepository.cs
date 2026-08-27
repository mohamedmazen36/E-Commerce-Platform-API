using ECommercePlatform.DataAccess.Context;
using ECommercePlatform.DataAccess.Entities;
using ECommercePlatform.DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommercePlatform.DataAccess.Repositories.Implementations
{
    public class PaymentRepository : IPaymentRepository
    {
        private readonly ECommercePlatformDbContext _context;

        public PaymentRepository(ECommercePlatformDbContext context)
        {
            _context = context;
        }

        public async Task<List<Payment>> GetAllAsync()
        {
            return await _context.Payments
                .AsNoTracking()
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();
        }

        public async Task<Payment?> GetByIdAsync(long id)
        {
            if (id <= 0)
                return null;

            return await _context.Payments.FindAsync(id);
        }

        public async Task<List<Payment>> GetByOrderIdAsync(long orderId)
        {
            if (orderId <= 0)
                return new List<Payment>();

            return await _context.Payments
                .AsNoTracking()
                .Where(p => p.OrderId == orderId)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();
        }

        public async Task AddAsync(Payment payment)
        {
            if (payment == null)
                return;

            await _context.Payments.AddAsync(payment);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Payment payment)
        {
            if (payment == null)
                return;

            _context.Payments.Update(payment);
            await _context.SaveChangesAsync();
        }
    }
}