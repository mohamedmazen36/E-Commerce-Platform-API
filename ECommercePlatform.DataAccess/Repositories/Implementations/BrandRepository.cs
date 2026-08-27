using ECommercePlatform.DataAccess.Context;
using ECommercePlatform.DataAccess.Entities;
using ECommercePlatform.DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommercePlatform.DataAccess.Repositories.Implementations
{
    public class BrandRepository : IBrandRepository
    {
        private readonly ECommercePlatformDbContext _context;

        public BrandRepository(ECommercePlatformDbContext context)
        {
            _context = context;
        }

        public async Task<List<Brand>> GetAllAsync()
        {
            return await _context.Brands
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Brand?> GetByIdAsync(int brandId)
        {
            return await _context.Brands
                .FirstOrDefaultAsync(b => b.BrandId == brandId);
        }

        public async Task<bool> ExistsByNameOrSlugAsync(string name, string slug, int? excludeId = null)
        {
            return await _context.Brands
                .AsNoTracking()
                .AnyAsync(b => (!excludeId.HasValue || b.BrandId != excludeId.Value)
                            && (b.Name == name || b.Slug == slug));
        }

        public async Task AddAsync(Brand brand)
        {
            await _context.Brands.AddAsync(brand);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Brand brand)
        {
            _context.Brands.Update(brand);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Brand brand)
        {
            _context.Brands.Remove(brand);
            await _context.SaveChangesAsync();
        }
    }
}