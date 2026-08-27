using ECommercePlatform.Business.DTOs.ProductVariants;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.Business.Services.Interfaces
{
    public interface IProductVariantService
    {
        Task<List<ProductVariantDto>> GetAllAsync();

        Task<ProductVariantDto?> GetByIdAsync(long id);

        Task<List<ProductVariantDto>> GetByProductIdAsync(long productId);

        Task<ProductVariantDto?> AddAsync(ProductVariantRequestDto dto);

        Task<bool> UpdateAsync(long id, ProductVariantRequestDto dto);

        Task<bool> DeleteAsync(long id);
    }
}
