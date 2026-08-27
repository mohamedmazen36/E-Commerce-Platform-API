using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Attribute = ECommercePlatform.DataAccess.Entities.Attribute;
namespace ECommercePlatform.DataAccess.Repositories.Interfaces
{
    public interface IAttributeRepository
    {
        Task<bool> ExistsByNameAsync(string name);
        Task<List<Attribute>> GetAllAsync();

        Task<Attribute?> GetByIdAsync(int attributeId);

        Task AddAsync(Attribute attribute);

        Task UpdateAsync(Attribute attribute);

        Task DeleteAsync(int attributeId);
    }
}
