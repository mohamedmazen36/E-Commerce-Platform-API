using System;
using System.Collections.Generic;

namespace ECommercePlatform.DataAccess.Entities;

public partial class EmailVerificationToken
{
    public long EmailVerificationTokenId { get; set; }

    public long UserId { get; set; }

    public string TokenHash { get; set; } = null!;

    public DateTime ExpiresAt { get; set; }

    public DateTime? UsedAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual User User { get; set; } = null!;
}
