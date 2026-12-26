using System;
using System.Collections.Generic;

namespace prjMarketPie.Models;

public partial class Category
{
    public int CategoryId { get; set; }

    public string CategoryName { get; set; } = null!;

    public string? Description { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedTime { get; set; }

    public int CreatedStaffId { get; set; }

    public string? CategoryGroup { get; set; }
}
