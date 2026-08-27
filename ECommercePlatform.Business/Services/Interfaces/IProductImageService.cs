using ECommercePlatform.Business.DTOs.ProductImages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.Business.Services.Interfaces
{
    public interface IProductImageService
    {
        Task<List<ProductImageDto>> GetAllAsync();
        Task<List<ProductImageDto>> GetByProductIdAsync(long productId);
        Task<ProductImageDto?> GetByIdAsync(long productImageId);
        Task<ProductImageDto> CreateAsync(CreateProductImageDto dto, int currentUserId);
        Task UpdateAsync(long productImageId, CreateProductImageDto dto, int currentUserId);
        Task DeleteAsync(long productImageId, int currentUserId);
    }
}
