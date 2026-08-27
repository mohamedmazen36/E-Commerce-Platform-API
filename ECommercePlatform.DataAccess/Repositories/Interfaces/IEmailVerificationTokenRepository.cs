using ECommercePlatform.DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.DataAccess.Repositories.Interfaces
{
    public interface IEmailVerificationTokenRepository
    {
        Task<EmailVerificationToken?> GetByTokenHashAsync(
            string tokenHash);

        Task<EmailVerificationToken?> GetByIdAsync(
            long id);

        Task AddAsync(
            EmailVerificationToken emailVerificationToken);

        Task UpdateAsync(
            EmailVerificationToken emailVerificationToken);
    }
}
