using ECommercePlatform.DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.DataAccess.Repositories.Interfaces
{
    public interface IProductCategoryRepository
    {
        Task<List<ProductCategory>> GetAllAsync();

        Task<ProductCategory?> GetByIdAsync(
            long productId,
            int categoryId);

        Task AddAsync(ProductCategory productCategory);

        Task UpdateAsync(ProductCategory productCategory);

        Task DeleteAsync(ProductCategory productCategory);

        Task<bool> ExistsAsync(
            long productId,
            int categoryId);
    }
}
