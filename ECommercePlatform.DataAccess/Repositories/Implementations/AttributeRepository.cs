using AttributeEntity = ECommercePlatform.DataAccess.Entities.Attribute;
using ECommercePlatform.DataAccess.Context;
using ECommercePlatform.DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommercePlatform.DataAccess.Repositories.Implementations
{
    public class AttributeRepository : IAttributeRepository
    {
        private readonly ECommercePlatformDbContext _context;

        public AttributeRepository(ECommercePlatformDbContext context)
        {
            _context = context;
        }
        public async Task<bool> ExistsByNameAsync(string name)
        {
            return await _context.Attributes
                .AnyAsync(a => a.Name.ToLower() == name.ToLower());
        }
        public async Task<List<AttributeEntity>> GetAllAsync()
        {
            return await _context.Attributes
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<AttributeEntity?> GetByIdAsync(int attributeId)
        {
            return await _context.Attributes.FindAsync(attributeId);
        }

        public async Task AddAsync(AttributeEntity attribute)
        {
            if (attribute == null)
                throw new ArgumentNullException(nameof(attribute));

            await _context.Attributes.AddAsync(attribute);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(AttributeEntity attribute)
        {
            if (attribute == null)
                throw new ArgumentNullException(nameof(attribute));

            _context.Attributes.Update(attribute);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int attributeId)
        {
            var attribute = await GetByIdAsync(attributeId);
            if (attribute != null)
            {
                _context.Attributes.Remove(attribute);
                await _context.SaveChangesAsync();
            }
        }
    }
}