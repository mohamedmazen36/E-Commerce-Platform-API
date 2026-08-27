using ECommercePlatform.Business.DTOs.Auth;
using ECommercePlatform.Business.DTOs.User;

namespace ECommercePlatform.Business.Services.Interfaces
{
    public interface IAuthService
    {
        Task<LoginResponseDto?> LoginAsync(
            LoginRequestDto dto);

        Task<UserDto?> RegisterAsync(
            RegisterRequestDto dto);

        Task<RefreshTokenResponseDto?> RefreshTokenAsync(
            RefreshTokenRequestDto dto);

        Task<bool> RevokeRefreshTokenAsync(
            RefreshTokenRequestDto dto);

        Task<bool> ForgotPasswordAsync(
            string email);

        Task<bool> ResetPasswordAsync(
            ResetPasswordRequestDto dto);

        Task<bool> SendEmailVerificationAsync(
            string email);

        Task<bool> VerifyEmailAsync(
            VerifyEmailRequestDto dto);
    }
}