using ECommercePlatform.Business.DTOs.Auth;

namespace ECommercePlatform.Business.Services.Interfaces
{
    public interface IEmailVerificationTokenService
    {
        Task<string?> CreateAsync(string email);

        Task<bool> VerifyEmailAsync(
            VerifyEmailRequestDto dto);
    }
}