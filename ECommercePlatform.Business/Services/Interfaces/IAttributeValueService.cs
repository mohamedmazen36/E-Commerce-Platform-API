using ECommercePlatform.Business.DTOs.AttributeValues;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.Business.Services.Interfaces
{
    public interface IAttributeValueService
    {
        Task<List<AttributeValueDto>> GetAllAsync();

        Task<List<AttributeValueDto>> GetByAttributeIdAsync(int attributeId);

        Task<AttributeValueDto?> GetByIdAsync(int attributeValueId);

        Task<AttributeValueDto> CreateAsync(CreateAttributeValueDto dto, long currentUserId);

        Task<AttributeValueDto?> UpdateAsync(int attributeValueId, CreateAttributeValueDto dto, long currentUserId);

        Task<bool> DeleteAsync(int attributeValueId, long currentUserId);
    }
}
