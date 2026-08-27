using ECommercePlatform.DataAccess.Context;
using ECommercePlatform.DataAccess.Entities;
using ECommercePlatform.DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommercePlatform.DataAccess.Repositories.Implementations
{
    public class ProductVariantRepository : IProductVariantRepository
    {
        private readonly ECommercePlatformDbContext _context;

        public ProductVariantRepository(ECommercePlatformDbContext context)
        {
            _context = context;
        }

        public async Task<List<ProductVariant>> GetAllAsync()
        {
            return await _context.ProductVariants
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<ProductVariant?> GetByIdAsync(long id)
        {
            if (id <= 0)
                return null;

            return await _context.ProductVariants.FindAsync(id);
        }

        public async Task<List<ProductVariant>> GetByProductIdAsync(long productId)
        {
            if (productId <= 0)
                return new List<ProductVariant>();

            return await _context.ProductVariants
                .AsNoTracking()
                .Where(pv => pv.ProductId == productId)
                .ToListAsync();
        }

        public async Task<ProductVariant?> GetBySkuAsync(string sku)
        {
            if (string.IsNullOrWhiteSpace(sku))
                return null;

            return await _context.ProductVariants
                .AsNoTracking()
                .FirstOrDefaultAsync(pv => pv.Sku == sku);
        }

        public async Task AddAsync(ProductVariant variant)
        {
            if (variant == null)
                return;

            await _context.ProductVariants.AddAsync(variant);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(ProductVariant variant)
        {
            if (variant == null)
                return;

            _context.ProductVariants.Update(variant);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> DeleteAsync(ProductVariant variant)
        {
            if (variant == null)
                return false;

            _context.ProductVariants.Remove(variant);
            var rowsAffected = await _context.SaveChangesAsync();
            return rowsAffected > 0;
        }
    }
}