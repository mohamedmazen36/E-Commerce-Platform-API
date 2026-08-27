using ECommercePlatform.DataAccess.Context;
using ECommercePlatform.DataAccess.Entities;
using ECommercePlatform.DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommercePlatform.Business.Repositories.Implementations
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly ECommercePlatformDbContext _context;

        public CategoryRepository(ECommercePlatformDbContext context)
        {
            _context = context;
        }

        public async Task<List<Category>> GetAllAsync()
        {
            return await _context.Categories
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Category?> GetByIdAsync(int id)
        {
            return await _context.Categories
                .FindAsync(id);
        }

        public async Task AddAsync(Category category)
        {
            await _context.Categories.AddAsync(category);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Category category)
        {
            _context.Categories.Update(category);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Category category)
        {
            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Categories
                .AsNoTracking()
                .AnyAsync(x => x.CategoryId == id);
        }

        public async Task<bool> ExistsBySlugAsync(
            string slug,
            int? categoryId = null)
        {
            return await _context.Categories
                .AsNoTracking()
                .AnyAsync(x =>
                    x.Slug == slug &&
                    (!categoryId.HasValue ||
                     x.CategoryId != categoryId.Value));
        }
    }
}