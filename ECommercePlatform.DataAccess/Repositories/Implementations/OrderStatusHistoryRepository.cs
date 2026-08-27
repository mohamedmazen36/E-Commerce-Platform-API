using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ECommercePlatform.DataAccess.Context;
using ECommercePlatform.DataAccess.Entities;
using ECommercePlatform.DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommercePlatform.DataAccess.Repositories;

public class OrderStatusHistoryRepository : IOrderStatusHistoryRepository
{
    private readonly ECommercePlatformDbContext _context;

    public OrderStatusHistoryRepository(ECommercePlatformDbContext context)
    {
        _context = context;
    }

    public async Task<OrderStatusHistory?> GetByIdAsync(long historyId)
    {
        return await _context.OrderStatusHistories.FindAsync(historyId);
    }

    public async Task<List<OrderStatusHistory>> GetByOrderIdAsync(long orderId)
    {
        return await _context.OrderStatusHistories
            .AsNoTracking()
            .Where(h => h.OrderId == orderId)
            .OrderByDescending(h => h.CreatedAt)
            .ToListAsync();
    }

    public async Task AddAsync(OrderStatusHistory history)
    {
        await _context.OrderStatusHistories.AddAsync(history);
    }
}