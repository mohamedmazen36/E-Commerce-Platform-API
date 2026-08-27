using ECommercePlatform.DataAccess.Context;
using ECommercePlatform.DataAccess.Entities;
using ECommercePlatform.DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommercePlatform.DataAccess.Repositories.Implementations
{
    public class AttributeValueRepository : IAttributeValueRepository
    {
        private readonly ECommercePlatformDbContext _context;

        public AttributeValueRepository(ECommercePlatformDbContext context)
        {
            _context = context;
        }

        public async Task<List<AttributeValue>> GetAllAsync()
        {
            return await _context.AttributeValues
                .Include(av => av.Attribute)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<List<AttributeValue>> GetByAttributeIdAsync(int attributeId)
        {
            return await _context.AttributeValues
                .Include(av => av.Attribute)
                .Where(av => av.AttributeId == attributeId)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<AttributeValue?> GetByIdAsync(int attributeValueId)
        {
            return await _context.AttributeValues
                .Include(av => av.Attribute)
                .FirstOrDefaultAsync(av => av.AttributeValueId == attributeValueId);
        }

        public async Task<bool> ExistsAsync(int attributeId, string value)
        {
            return await _context.AttributeValues
                .AnyAsync(av => av.AttributeId == attributeId && av.Value.ToLower() == value.ToLower());
        }

        public async Task AddAsync(AttributeValue attributeValue)
        {
            if (attributeValue == null)
                throw new ArgumentNullException(nameof(attributeValue));

            await _context.AttributeValues.AddAsync(attributeValue);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(AttributeValue attributeValue)
        {
            if (attributeValue == null)
                throw new ArgumentNullException(nameof(attributeValue));

            _context.AttributeValues.Update(attributeValue);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int attributeValueId)
        {
            var entity = await _context.AttributeValues.FindAsync(attributeValueId);
            if (entity != null)
            {
                _context.AttributeValues.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
    }
}