using System;
using System.Collections.Generic;

namespace prjMarketPie.Models;

public partial class CategoryRequiredDocument
{
    public int CategoryId { get; set; }

    public int DocumentTypeId { get; set; }

    public bool IsRequired { get; set; }

    public DateTime CreatedTime { get; set; }
}
