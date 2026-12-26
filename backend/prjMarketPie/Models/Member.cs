using System;
using System.Collections.Generic;

namespace prjMarketPie.Models;

public partial class Member
{
    public int MemberId { get; set; }

    public int AccountId { get; set; }

    public int RoleId { get; set; }

    public string Name { get; set; } = null!;

    public string? NickName { get; set; }

    public string? Phone { get; set; }

    public string? ProfileImage { get; set; }

    public DateTime CreatedTime { get; set; }
}
