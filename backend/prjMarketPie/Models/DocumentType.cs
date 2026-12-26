using System;
using System.Collections.Generic;

namespace prjMarketPie.Models;

public partial class DocumentType
{
    public int DocumentTypeId { get; set; }

    public string DocumentName { get; set; } = null!;

    public string? Description { get; set; }

    public bool NeedNumber { get; set; }

    public bool NeedExpiry { get; set; }

    public bool IsSensitive { get; set; }

    public int SortOrder { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedTime { get; set; }
}
