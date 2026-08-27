using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ECommercePlatform.DataAccess.Context;
using ECommercePlatform.DataAccess.Entities;
using ECommercePlatform.DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommercePlatform.DataAccess.Repositories.Implementations;

public class CartItemRepository : ICartItemRepository
{
    private readonly ECommercePlatformDbContext _context;

    public CartItemRepository(ECommercePlatformDbContext context)
    {
        _context = context;
    }

    public async Task<CartItem?> GetByIdAsync(long cartItemId)
    {
        return await _context.CartItems.FindAsync(cartItemId);
    }

    public async Task<List<CartItem>> GetByCartIdAsync(long cartId)
    {
        return await _context.CartItems
            .AsNoTracking()
            .Include(ci => ci.ProductVariant)
            .Where(ci => ci.CartId == cartId)
            .ToListAsync();
    }

    public async Task<CartItem?> GetByCartAndVariantAsync(long cartId, long productVariantId)
    {
        return await _context.CartItems
            .AsNoTracking()
            .FirstOrDefaultAsync(ci => ci.CartId == cartId && ci.ProductVariantId == productVariantId);
    }

    public async Task AddAsync(CartItem cartItem)
    {
        await _context.CartItems.AddAsync(cartItem);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(CartItem cartItem)
    {
        _context.CartItems.Update(cartItem);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(CartItem cartItem)
    {
        _context.CartItems.Remove(cartItem);
        await _context.SaveChangesAsync();
    }
}