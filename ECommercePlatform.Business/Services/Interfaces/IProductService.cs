using ECommercePlatform.Business.DTOs.Products;

namespace ECommercePlatform.Business.Services.Interfaces
{
    public interface IProductService
    {
        Task<List<ProductDto>> GetAllAsync();
        Task<ProductDto?> GetByIdAsync(long productId);
        Task<ProductDto> CreateAsync(CreateProductDto dto, int currentUserId);
        Task UpdateAsync(long productId, CreateProductDto dto, int currentUserId);
        Task DeleteAsync(long productId, int currentUserId);
    }
}