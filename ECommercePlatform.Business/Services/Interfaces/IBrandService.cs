using ECommercePlatform.Business.DTOs.Brands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.Business.Services.Interfaces
{
    public interface IBrandService
    {
        Task<List<BrandDto>> GetAllAsync();
        Task<BrandDto?> GetByIdAsync(int brandId);
        Task<BrandDto> CreateAsync(CreateBrandDto dto, int currentUserId);
        Task UpdateAsync(int brandId, CreateBrandDto dto, int currentUserId);
        Task DeleteAsync(int brandId, int currentUserId);
    }
}
