using ECommercePlatform.Business.DTOs.ProductVariantAttribute;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.Business.Services.Interfaces
{
    public interface IProductVariantAttributeService
    {
        Task<List<ProductVariantAttributeDto>> GetByVariantIdAsync(long variantId);
        Task<ProductVariantAttributeDto> CreateAsync(ProductVariantAttributeRequestDto dto);
        Task<bool> DeleteAsync(long variantId, int attributeValueId);
    }
}
