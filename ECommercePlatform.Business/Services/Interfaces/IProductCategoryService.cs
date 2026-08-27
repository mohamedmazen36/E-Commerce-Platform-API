using ECommercePlatform.Business.DTOs.NewFoldeProductCategoriesr;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.Business.Services.Interfaces
{
   
    public interface IProductCategoryService
    {
        Task<List<ProductCategoryResponseDto>> GetAllAsync();

        Task<ProductCategoryResponseDto?> GetByIdAsync(
            long productId,
            int categoryId);

        Task<ProductCategoryResponseDto> CreateAsync(
            CreateProductCategoryDto dto);

        Task<bool> UpdateAsync(
            long productId,
            int categoryId,
            UpdateProductCategoryDto dto);

        Task<bool> DeleteAsync(
            long productId,
            int categoryId);
    }
}
