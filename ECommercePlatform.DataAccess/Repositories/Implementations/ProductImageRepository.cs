using ECommercePlatform.DataAccess.Context;
using ECommercePlatform.DataAccess.Entities;
using ECommercePlatform.DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommercePlatform.DataAccess.Repositories.Implementations
{
    public class ProductImageRepository : IProductImageRepository
    {
        private readonly ECommercePlatformDbContext _context;

        public ProductImageRepository(ECommercePlatformDbContext context)
        {
            _context = context;
        }

        public async Task<List<ProductImage>> GetAllAsync()
        {
            return await _context.ProductImages
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<List<ProductImage>> GetByProductIdAsync(long productId)
        {
            return await _context.ProductImages
                .Where(img => img.ProductId == productId)
                .OrderBy(img => img.SortOrder)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<ProductImage?> GetByIdAsync(long productImageId)
        {
            return await _context.ProductImages.FindAsync(productImageId);
        }

        public async Task AddAsync(ProductImage image)
        {
            await _context.ProductImages.AddAsync(image);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(ProductImage image)
        {
            _context.ProductImages.Update(image);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(ProductImage image)
        {
            _context.ProductImages.Remove(image);
            await _context.SaveChangesAsync();
        }
    }
}