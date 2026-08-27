namespace ECommercePlatform.Business.Services.Interfaces
{
    public interface IRefreshTokenService
    {
        Task<string> CreateAsync(long userId);

        Task<long?> GetUserIdByTokenAsync(string token);

        Task<bool> ValidateAsync(string token);

        Task<string?> RotateAsync(string oldToken, long userId);

        Task<bool> RevokeAsync(string token);
    }
}