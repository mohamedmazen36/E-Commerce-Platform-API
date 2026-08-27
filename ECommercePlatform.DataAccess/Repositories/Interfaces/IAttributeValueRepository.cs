using ECommercePlatform.DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.DataAccess.Repositories.Interfaces
{
    public interface IAttributeValueRepository
    {
        Task<List<AttributeValue>> GetAllAsync();

        Task<List<AttributeValue>> GetByAttributeIdAsync(int attributeId);

        Task<AttributeValue?> GetByIdAsync(int attributeValueId);

        Task<bool> ExistsAsync(int attributeId, string value);

        Task AddAsync(AttributeValue attributeValue);

        Task UpdateAsync(AttributeValue attributeValue);

        Task DeleteAsync(int attributeValueId);
    }
}
