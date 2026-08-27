using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.Business.DTOs.Auth
{
    public class SendEmailVerificationRequestDto
    {
        public string Email { get; set; } = string.Empty;
    }
}
