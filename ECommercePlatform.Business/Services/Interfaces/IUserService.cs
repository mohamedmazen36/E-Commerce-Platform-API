using ECommercePlatform.Business.DTOs.User;

namespace ECommercePlatform.Business.Services.Interfaces
{
    public interface IUserService
    {
        Task<List<UserDto>> GetAllAsync();

        Task<UserDto?> GetByIdAsync(long id);

        Task<UserDto> CreateAsync(UserRequestDto dto);

        Task<UserDto?> UpdateAsync(long id, UserRequestDto dto);

        Task<bool> DeleteAsync(long id);

        Task<string?> LoginAsync(LoginRequestDto dto);
    }
}