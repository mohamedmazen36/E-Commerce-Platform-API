using ECommercePlatform.DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.DataAccess.Repositories.Interfaces
{
    public interface IPasswordResetTokenRepository
    {
        Task<PasswordResetToken?> GetByTokenHashAsync(
            string tokenHash);

        Task<PasswordResetToken?> GetByIdAsync(
            long id);

        Task AddAsync(
            PasswordResetToken passwordResetToken);

        Task UpdateAsync(
            PasswordResetToken passwordResetToken);
    }
}
