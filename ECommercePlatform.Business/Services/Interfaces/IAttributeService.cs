using ECommercePlatform.Business.DTOs.Attributes;

namespace ECommercePlatform.Business.Services.Interfaces
{
    public interface IAttributeService
    {
        Task<List<AttributeDto>> GetAllAsync();

        Task<AttributeDto?> GetByIdAsync(int attributeId);

        Task<AttributeDto> CreateAsync(CreateAttributeDto dto, long currentUserId);

        Task<AttributeDto?> UpdateAsync(int attributeId, CreateAttributeDto dto, long currentUserId);

        Task<bool> DeleteAsync(int attributeId, long currentUserId);
    }
}