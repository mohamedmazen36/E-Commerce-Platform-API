using ECommercePlatform.DataAccess.Context;
using ECommercePlatform.DataAccess.Entities;
using ECommercePlatform.DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommercePlatform.Business.Repositories.Implementations
{
    public class ProductCategoryRepository : IProductCategoryRepository
    {
        private readonly ECommercePlatformDbContext _context;

        public ProductCategoryRepository(
            ECommercePlatformDbContext context)
        {
            _context = context;
        }

        public async Task<List<ProductCategory>> GetAllAsync()
        {
            return await _context.ProductCategories
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<ProductCategory?> GetByIdAsync(
            long productId,
            int categoryId)
        {
            return await _context.ProductCategories
                .FindAsync(productId, categoryId);
        }

        public async Task AddAsync(
            ProductCategory productCategory)
        {
            await _context.ProductCategories
                .AddAsync(productCategory);
        }

        public Task UpdateAsync(
            ProductCategory productCategory)
        {
            _context.ProductCategories
                .Update(productCategory);

            return Task.CompletedTask;
        }

        public Task DeleteAsync(
            ProductCategory productCategory)
        {
            _context.ProductCategories
                .Remove(productCategory);

            return Task.CompletedTask;
        }

        public async Task<bool> ExistsAsync(
            long productId,
            int categoryId)
        {
            return await _context.ProductCategories
                .AnyAsync(x =>
                    x.ProductId == productId &&
                    x.CategoryId == categoryId);
        }
    }
}