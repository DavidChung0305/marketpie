using System;
using System.Collections.Generic;

namespace prjMarketPie.Models;

public partial class Market
{
    public int MarketId { get; set; }

    public string MarketNo { get; set; } = null!;

    public int OrganizerId { get; set; }

    public string MarketName { get; set; } = null!;

    public string? Description { get; set; }

    public string? PosterUrl { get; set; }

    public string? ContactEmail { get; set; }

    public DateTime? StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    public DateTime? ApplicationStartDate { get; set; }

    public DateTime? ApplicationEndDate { get; set; }

    public string? City { get; set; }

    public string? District { get; set; }

    public string? Address { get; set; }

    public int Status { get; set; }

    public int ReviewStatus { get; set; }

    public string? ReviewNote { get; set; }

    public DateTime? ReviewedTime { get; set; }

    public int? ReviewedBy { get; set; }

    public decimal? BoothFee { get; set; }

    public int? BoothLimit { get; set; }

    public string? RecruitmentRequirements { get; set; }

    public string? BoothLayoutUrl { get; set; }

    public DateTime? SubmittedTime { get; set; }

    public DateTime CreatedTime { get; set; }

    public DateTime? UpdatedTime { get; set; }

    public decimal? BoothWidth { get; set; }

    public decimal? BoothDepth { get; set; }

    public DateTime? CorrectionDeadline { get; set; }

    public DateTime? BoothAssignmentStartedAt { get; set; }

    public DateTime? BoothAssignmentPublishedAt { get; set; }
}
