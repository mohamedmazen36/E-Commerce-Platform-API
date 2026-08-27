using ECommercePlatform.Business.DTOs.Auth;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.Business.Services.Interfaces
{
    public interface IPasswordResetTokenService
    {
        Task<string?> CreateAsync(string email);

        Task<bool> ResetPasswordAsync(
            ResetPasswordRequestDto dto);
    }
}
