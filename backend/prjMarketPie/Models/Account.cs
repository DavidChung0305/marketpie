using System;
using System.Collections.Generic;

namespace prjMarketPie.Models;

public partial class Account
{
    public int AccountId { get; set; }

    public string AccountEmail { get; set; } = null!;

    public string Password { get; set; } = null!;

    public int Status { get; set; }

    public DateTime CreatedTime { get; set; }

    public DateTime? LastLogIn { get; set; }

    public bool MustChangePassword { get; set; }

    public string? PasswordResetTokenHash { get; set; }

    public DateTime? PasswordResetExpiresAt { get; set; }

    public DateTime? PasswordResetUsedAt { get; set; }
}
