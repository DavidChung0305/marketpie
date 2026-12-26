using System;
using System.Collections.Generic;

namespace prjMarketPie.Models;

public partial class VendorDocument
{
    public int VendorDocumentId { get; set; }

    public int VendorId { get; set; }

    public string DocumentType { get; set; } = null!;

    public string? DocumentName { get; set; }

    public string? DocumentPicture { get; set; }

    public DateTime? ExpiryDate { get; set; }

    public int VerificationStatus { get; set; }

    public int? StaffId { get; set; }

    public DateTime CreatedTime { get; set; }

    public int? DocumentTypeId { get; set; }

    public string? DocumentNo { get; set; }
}
