using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.Business.Services.Interfaces
{
    public interface IJwtService
    {
        string GenerateToken(
            long userId,
            string username,
            IEnumerable<string> roles);
    }
}
