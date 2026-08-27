using ECommercePlatform.DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.DataAccess.Repositories.Interfaces
{
    public interface IProductVariantRepository
    {
        Task<List<ProductVariant>> GetAllAsync();

        Task<ProductVariant?> GetByIdAsync(long id);

        Task<List<ProductVariant>> GetByProductIdAsync(long productId);

        Task<ProductVariant?> GetBySkuAsync(string sku);

        Task AddAsync(ProductVariant variant);

        Task UpdateAsync(ProductVariant variant);

        Task<bool> DeleteAsync(ProductVariant variant);
    }
}
