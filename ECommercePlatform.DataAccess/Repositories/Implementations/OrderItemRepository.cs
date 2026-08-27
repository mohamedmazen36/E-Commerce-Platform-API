using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ECommercePlatform.DataAccess.Context;
using ECommercePlatform.DataAccess.Entities;
using ECommercePlatform.DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommercePlatform.DataAccess.Repositories.Implementations;

public class OrderItemRepository : IOrderItemRepository
{
    private readonly ECommercePlatformDbContext _context;

    public OrderItemRepository(ECommercePlatformDbContext context)
    {
        _context = context;
    }

    public async Task<OrderItem?> GetByIdAsync(long orderItemId)
    {
        return await _context.OrderItems
            .Include(oi => oi.ProductVariant)
            .FirstOrDefaultAsync(oi => oi.OrderItemId == orderItemId);
    }

    public async Task<List<OrderItem>> GetByOrderIdAsync(long orderId)
    {
        return await _context.OrderItems
            .AsNoTracking()
            .Where(oi => oi.OrderId == orderId)
            .ToListAsync();
    }

    public async Task AddAsync(OrderItem orderItem)
    {
        await _context.OrderItems.AddAsync(orderItem);
    }

    public async Task AddRangeAsync(IEnumerable<OrderItem> orderItems)
    {
        await _context.OrderItems.AddRangeAsync(orderItems);
    }

    public Task UpdateAsync(OrderItem orderItem)
    {
        _context.OrderItems.Update(orderItem);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(OrderItem orderItem)
    {
        _context.OrderItems.Remove(orderItem);
        return Task.CompletedTask;
    }
}