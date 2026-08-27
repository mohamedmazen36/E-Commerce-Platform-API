using ECommercePlatform.DataAccess.Context;
using ECommercePlatform.DataAccess.Entities;
using ECommercePlatform.DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommercePlatform.DataAccess.Repositories.Implementations
{
    public class ProductVariantAttributeRepository
        : IProductVariantAttributeRepository
    {
        private readonly ECommercePlatformDbContext _context;

        public ProductVariantAttributeRepository(
            ECommercePlatformDbContext context)
        {
            _context = context;
        }

        public async Task<List<ProductVariantAttribute>>
            GetByVariantIdAsync(long variantId)
        {
            return await _context.ProductVariantAttributes
                .Include(pva => pva.AttributeValue)
                    .ThenInclude(av => av.Attribute)
                .Where(pva => pva.ProductVariantId == variantId)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task AddAsync(
            ProductVariantAttribute productVariantAttribute)
        {
            await _context.ProductVariantAttributes
                .AddAsync(productVariantAttribute);

            await _context.SaveChangesAsync();
        }

        public async Task<bool> DeleteAsync(
            long variantId,
            int attributeValueId)
        {
            var entity = await _context.ProductVariantAttributes
                .FindAsync(variantId, attributeValueId);

            if (entity == null)
                return false;

            _context.ProductVariantAttributes.Remove(entity);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}