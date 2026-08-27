using ECommercePlatform.DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.DataAccess.Repositories.Interfaces
{
    public interface IProductImageRepository
    {
        Task<List<ProductImage>> GetAllAsync();
        Task<List<ProductImage>> GetByProductIdAsync(long productId);
        Task<ProductImage?> GetByIdAsync(long productImageId);
        Task AddAsync(ProductImage image);
        Task UpdateAsync(ProductImage image);
        Task DeleteAsync(ProductImage image);
    }
}
