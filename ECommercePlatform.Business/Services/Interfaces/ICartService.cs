using ECommercePlatform.Business.DTOs.Carts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.Business.Services.Interfaces
{
    public interface ICartService
    {
        Task<List<CartDto>> GetAllAsync();
        Task<CartDto?> GetByIdAsync(long cartId);
        Task<CartDto?> GetByUserIdAsync(long userId);
        Task<CartDto> CreateAsync(CreateCartDto dto, int currentUserId);
        Task DeleteAsync(long cartId, int currentUserId);
    }
}
