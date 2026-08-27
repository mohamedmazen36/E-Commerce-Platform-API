using ECommercePlatform.DataAccess.Entities;

namespace ECommercePlatform.DataAccess.Repositories.Interfaces
{
    public interface IBrandRepository
    {
        Task<List<Brand>> GetAllAsync();
        Task<Brand?> GetByIdAsync(int brandId);
        Task<bool> ExistsByNameOrSlugAsync(string name, string slug, int? excludeId = null);
        Task AddAsync(Brand brand);
        Task UpdateAsync(Brand brand);
        Task DeleteAsync(Brand brand);
    }
}