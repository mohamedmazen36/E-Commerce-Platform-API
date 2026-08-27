using ECommercePlatform.DataAccess.Context;
using ECommercePlatform.DataAccess.Entities;
using ECommercePlatform.DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommercePlatform.DataAccess.Repositories.Implementations
{
    public class ProductRepository : IProductRepository
    {
        private readonly ECommercePlatformDbContext _context;

        public ProductRepository(ECommercePlatformDbContext context)
        {
            _context = context;
        }

        public async Task<List<Product>> GetAllAsync()
        {
            return await _context.Products
                .Include(p => p.Brand)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Product?> GetByIdAsync(long productId)
        {
            return await _context.Products.FindAsync(productId);
        }

        public async Task<bool> ExistsBySlugAsync(string slug, long? excludeId = null)
        {
            return await _context.Products
                .AsNoTracking()
                .AnyAsync(p => (!excludeId.HasValue || p.ProductId != excludeId.Value)
                            && p.Slug == slug);
        }

        public async Task AddAsync(Product product)
        {
            await _context.Products.AddAsync(product);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Product product)
        {
            _context.Products.Update(product);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Product product)
        {
            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
        }
    }
}