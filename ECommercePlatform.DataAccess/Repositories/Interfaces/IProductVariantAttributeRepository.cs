using ECommercePlatform.DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.DataAccess.Repositories.Interfaces
{
    public interface IProductVariantAttributeRepository
    {
        Task<List<ProductVariantAttribute>> GetByVariantIdAsync(long variantId);

        Task AddAsync(ProductVariantAttribute variantAttribute);

        Task<bool> DeleteAsync(long variantId, int attributeValueId);
    }
}
