using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace prjMarketPie.Models;

public partial class MarketpiedbContext : DbContext
{
    public MarketpiedbContext()
    {
    }

    public MarketpiedbContext(DbContextOptions<MarketpiedbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Account> Accounts { get; set; }

    public virtual DbSet<AccountSuspension> AccountSuspensions { get; set; }

    public virtual DbSet<Category> Categories { get; set; }

    public virtual DbSet<CategoryRequiredDocument> CategoryRequiredDocuments { get; set; }

    public virtual DbSet<DocumentType> DocumentTypes { get; set; }

    public virtual DbSet<ListingCreditUsage> ListingCreditUsages { get; set; }

    public virtual DbSet<ListingPlan> ListingPlans { get; set; }

    public virtual DbSet<ListingPlanPurchase> ListingPlanPurchases { get; set; }

    public virtual DbSet<LogInLog> LogInLogs { get; set; }

    public virtual DbSet<Market> Markets { get; set; }

    public virtual DbSet<MarketAnnouncement> MarketAnnouncements { get; set; }

    public virtual DbSet<MarketBooth> MarketBooths { get; set; }

    public virtual DbSet<MarketCategory> MarketCategories { get; set; }

    public virtual DbSet<MarketChangeRequest> MarketChangeRequests { get; set; }

    public virtual DbSet<MarketImage> MarketImages { get; set; }

    public virtual DbSet<MarketPromotion> MarketPromotions { get; set; }

    public virtual DbSet<MarketSchedule> MarketSchedules { get; set; }

    public virtual DbSet<Member> Members { get; set; }

    public virtual DbSet<MemberBrandFollow> MemberBrandFollows { get; set; }

    public virtual DbSet<MemberMarketFavorite> MemberMarketFavorites { get; set; }

    public virtual DbSet<Notification> Notifications { get; set; }

    public virtual DbSet<Organizer> Organizers { get; set; }

    public virtual DbSet<OrganizerRecord> OrganizerRecords { get; set; }

    public virtual DbSet<Payment> Payments { get; set; }

    public virtual DbSet<Permission> Permissions { get; set; }

    public virtual DbSet<PromotionPlan> PromotionPlans { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<RolePermission> RolePermissions { get; set; }

    public virtual DbSet<Staff> Staffs { get; set; }

    public virtual DbSet<SupportTicket> SupportTickets { get; set; }

    public virtual DbSet<Vendor> Vendors { get; set; }

    public virtual DbSet<VendorAnnouncement> VendorAnnouncements { get; set; }

    public virtual DbSet<SystemAnnouncement> SystemAnnouncements { get; set; }

    public virtual DbSet<VendorApplication> VendorApplications { get; set; }

    public virtual DbSet<VendorCategory> VendorCategories { get; set; }

    public virtual DbSet<VendorDocument> VendorDocuments { get; set; }

    public virtual DbSet<VendorEvent> VendorEvents { get; set; }

    public virtual DbSet<VendorImage> VendorImages { get; set; }

    public virtual DbSet<VendorMarketAbsence> VendorMarketAbsences { get; set; }

    public virtual DbSet<VendorMarketFavorite> VendorMarketFavorites { get; set; }

    public virtual DbSet<VendorOrganizerFollow> VendorOrganizerFollows { get; set; }

    public virtual DbSet<VendorProduct> VendorProducts { get; set; }

    public virtual DbSet<VendorRecord> VendorRecords { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Account>(entity =>
        {
            entity.HasIndex(e => e.AccountEmail, "IX_Accounts").IsUnique();

            entity.Property(e => e.AccountId).HasColumnName("AccountID");
            entity.Property(e => e.AccountEmail)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.CreatedTime)
                .HasDefaultValueSql("(getdate())", "DF_Accounts_CreatedTime")
                .HasColumnType("datetime");
            entity.Property(e => e.LastLogIn).HasColumnType("datetime");
            entity.Property(e => e.Password)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.MustChangePassword)
                .HasDefaultValue(false);
            entity.Property(e => e.PasswordResetTokenHash)
                .HasMaxLength(64)
                .IsUnicode(true);
            entity.Property(e => e.PasswordResetExpiresAt)
                .HasColumnType("datetime2");
            entity.Property(e => e.PasswordResetUsedAt)
                .HasColumnType("datetime2");
        });

        modelBuilder.Entity<AccountSuspension>(entity =>
        {
            entity.HasKey(e => e.SuspensionId);

            entity.Property(e => e.SuspensionId).HasColumnName("SuspensionID");
            entity.Property(e => e.AccountId).HasColumnName("AccountID");
            entity.Property(e => e.CreatedTime)
                .HasDefaultValueSql("(getdate())", "DF_AccountSuspensions_CreatedTime")
                .HasColumnType("datetime");
            entity.Property(e => e.EndTime).HasColumnType("datetime");
            entity.Property(e => e.Reason).HasMaxLength(500);
            entity.Property(e => e.StaffId).HasColumnName("StaffID");
            entity.Property(e => e.StartTime).HasColumnType("datetime");
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.Property(e => e.CategoryId).HasColumnName("CategoryID");
            entity.Property(e => e.CategoryGroup).HasMaxLength(20);
            entity.Property(e => e.CategoryName).HasMaxLength(60);
            entity.Property(e => e.CreatedStaffId).HasColumnName("CreatedStaffID");
            entity.Property(e => e.CreatedTime)
                .HasDefaultValueSql("(getdate())", "DF_Categories_CreatedTime")
                .HasColumnType("datetime");
            entity.Property(e => e.Description).HasMaxLength(500);
        });

        modelBuilder.Entity<CategoryRequiredDocument>(entity =>
        {
            entity.HasKey(e => new { e.CategoryId, e.DocumentTypeId });

            entity.Property(e => e.CategoryId).HasColumnName("CategoryID");
            entity.Property(e => e.DocumentTypeId).HasColumnName("DocumentTypeID");
            entity.Property(e => e.CreatedTime)
                .HasDefaultValueSql("(getdate())", "DF_CategoryRequiredDocuments_CreatedTime")
                .HasColumnType("datetime");
        });

        modelBuilder.Entity<DocumentType>(entity =>
        {
            entity.HasIndex(e => e.DocumentName, "UQ_DocumentTypes_DocumentName").IsUnique();

            entity.Property(e => e.DocumentTypeId).HasColumnName("DocumentTypeID");
            entity.Property(e => e.CreatedTime)
                .HasDefaultValueSql("(getdate())", "DF_DocumentTypes_CreatedTime")
                .HasColumnType("datetime");
            entity.Property(e => e.Description).HasMaxLength(200);
            entity.Property(e => e.DocumentName).HasMaxLength(50);
            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF_DocumentTypes_IsActive");
        });

        modelBuilder.Entity<ListingCreditUsage>(entity =>
        {
            entity.HasKey(e => e.CreditUsageId);

            entity.HasIndex(e => e.MarketId, "UX_ListingCreditUsages_ActiveMarket")
                .IsUnique()
                .HasFilter("([ReturnedTime] IS NULL)");

            entity.Property(e => e.CreditUsageId).HasColumnName("CreditUsageID");
            entity.Property(e => e.MarketId).HasColumnName("MarketID");
            entity.Property(e => e.PurchaseId).HasColumnName("PurchaseID");
            entity.Property(e => e.ReturnReason).HasMaxLength(200);
            entity.Property(e => e.UsedTime)
                .HasDefaultValueSql("(getdate())", "DF_ListingCreditUsages_UsedTime")
                .HasColumnType("datetime");
        });

        modelBuilder.Entity<ListingPlan>(entity =>
        {
            entity.Property(e => e.ListingPlanId).HasColumnName("ListingPlanID");
            entity.Property(e => e.CreatedStaffId).HasColumnName("CreatedStaffID");
            entity.Property(e => e.CreatedTime)
                .HasDefaultValueSql("(getdate())", "DF_ListingPlans_CreatedTime")
                .HasColumnType("datetime");
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.PlanName).HasMaxLength(60);
            entity.Property(e => e.Price).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.UpdatedTime).HasColumnType("datetime");
        });

        modelBuilder.Entity<ListingPlanPurchase>(entity =>
        {
            entity.HasKey(e => e.PurchaseId);

            entity.Property(e => e.PurchaseId).HasColumnName("PurchaseID");
            entity.Property(e => e.ExpireDate).HasColumnType("datetime");
            entity.Property(e => e.ListingPlanId).HasColumnName("ListingPlanID");
            entity.Property(e => e.OrganizerId).HasColumnName("OrganizerID");
            entity.Property(e => e.PaymentId).HasColumnName("PaymentID");
            entity.Property(e => e.PurchasePrice).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.PurchasedTime)
                .HasDefaultValueSql("(getdate())", "DF_ListingPlanPurchases_PurchasedTime")
                .HasColumnType("datetime");
            entity.Property(e => e.StartDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<LogInLog>(entity =>
        {
            entity.Property(e => e.LogInLogId).HasColumnName("LogInLogID");
            entity.Property(e => e.AccountId).HasColumnName("AccountID");
            entity.Property(e => e.FailureReason).HasMaxLength(100);
            entity.Property(e => e.Ipaddress)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("IPAddress");
            entity.Property(e => e.LogInTime)
                .HasDefaultValueSql("(getdate())", "DF_LogInLogs_LogInTime")
                .HasColumnType("datetime");
        });

        modelBuilder.Entity<Market>(entity =>
        {
            entity.HasIndex(e => e.MarketNo, "IX_Markets").IsUnique();

            entity.Property(e => e.MarketId).HasColumnName("MarketID");
            entity.Property(e => e.Address).HasMaxLength(200);
            entity.Property(e => e.ApplicationEndDate).HasColumnType("datetime");
            entity.Property(e => e.ApplicationStartDate).HasColumnType("datetime");
            entity.Property(e => e.BoothDepth).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.BoothFee).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.BoothLayoutUrl).HasMaxLength(200);
            entity.Property(e => e.BoothWidth).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.City).HasMaxLength(20);
            entity.Property(e => e.ContactEmail).HasMaxLength(200);
            entity.Property(e => e.CreatedTime)
                .HasDefaultValueSql("(getdate())", "DF_Markets_CreatedTime")
                .HasColumnType("datetime");
            entity.Property(e => e.District).HasMaxLength(20);
            entity.Property(e => e.EndDate).HasColumnType("datetime");
            entity.Property(e => e.MarketName).HasMaxLength(60);
            entity.Property(e => e.MarketNo)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.OrganizerId).HasColumnName("OrganizerID");
            entity.Property(e => e.PosterUrl).HasMaxLength(500);
            entity.Property(e => e.ReviewNote).HasMaxLength(200);
            entity.Property(e => e.ReviewedTime).HasColumnType("datetime");
            entity.Property(e => e.StartDate).HasColumnType("datetime");
            entity.Property(e => e.UpdatedTime).HasColumnType("datetime");
        });

        modelBuilder.Entity<MarketAnnouncement>(entity =>
        {
            entity.HasKey(e => e.AnnouncementId);

            entity.Property(e => e.AnnouncementId).HasColumnName("AnnouncementID");
            entity.Property(e => e.Content).HasMaxLength(1000);
            entity.Property(e => e.CreatedTime)
                .HasDefaultValueSql("(getdate())", "DF_MarketAnnouncements_CreatedTime")
                .HasColumnType("datetime");
            entity.Property(e => e.ExpireTime).HasColumnType("datetime");
            entity.Property(e => e.MarketId).HasColumnName("MarketID");
            entity.Property(e => e.OrganizerId).HasColumnName("OrganizerID");
            entity.Property(e => e.PublishTime).HasColumnType("datetime");
            entity.Property(e => e.Title).HasMaxLength(100);
        });

        modelBuilder.Entity<MarketBooth>(entity =>
        {
            entity.HasIndex(e => new { e.MarketId, e.BoothNumber }, "UQ_MarketBooths_MarketID_BoothNumber").IsUnique();

            entity.Property(e => e.MarketBoothId).HasColumnName("MarketBoothID");
            entity.Property(e => e.BoothNumber)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.MarketId).HasColumnName("MarketID");
            entity.Property(e => e.VendorApplicationId).HasColumnName("VendorApplicationID");
        });

        modelBuilder.Entity<MarketCategory>(entity =>
        {
            entity.HasKey(e => new { e.MarketId, e.CategoryId });

            entity.Property(e => e.MarketId).HasColumnName("MarketID");
            entity.Property(e => e.CategoryId).HasColumnName("CategoryID");
        });

        modelBuilder.Entity<MarketChangeRequest>(entity =>
        {
            entity.HasKey(e => e.ChangeRequestId);

            entity.Property(e => e.ChangeRequestId).HasColumnName("ChangeRequestID");
            entity.Property(e => e.AdminNote).HasMaxLength(1000);
            entity.Property(e => e.CreatedTime)
                .HasDefaultValueSql("(getdate())", "DF_MarketChangeRequests_CreatedTime")
                .HasColumnType("datetime");
            entity.Property(e => e.MarketId).HasColumnName("MarketID");
            entity.Property(e => e.ProcessedTime).HasColumnType("datetime");
            entity.Property(e => e.RequestContent).HasMaxLength(1000);
        });

        modelBuilder.Entity<MarketImage>(entity =>
        {
            entity.Property(e => e.MarketImageId).HasColumnName("MarketImageID");
            entity.Property(e => e.CreatedTime)
                .HasDefaultValueSql("(getdate())", "DF_MarketImages_CreatedTime")
                .HasColumnType("datetime");
            entity.Property(e => e.ImageUrl).HasMaxLength(500);
            entity.Property(e => e.MarketId).HasColumnName("MarketID");
        });

        modelBuilder.Entity<MarketPromotion>(entity =>
        {
            entity.Property(e => e.MarketPromotionId).HasColumnName("MarketPromotionID");
            entity.Property(e => e.BannerImageUrl).HasMaxLength(500);
            entity.Property(e => e.CreatedTime)
                .HasDefaultValueSql("(getdate())", "DF_MarketPromotions_CreatedTime")
                .HasColumnType("datetime");
            entity.Property(e => e.DailyPrice).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.EndDate).HasColumnType("datetime");
            entity.Property(e => e.MarketId).HasColumnName("MarketID");
            entity.Property(e => e.PaymentId).HasColumnName("PaymentID");
            entity.Property(e => e.PromotionPlanId).HasColumnName("PromotionPlanID");
            entity.Property(e => e.StartDate).HasColumnType("datetime");
            entity.Property(e => e.TotalAmount).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.UpdatedTime).HasColumnType("datetime");
        });

        modelBuilder.Entity<MarketSchedule>(entity =>
        {
            entity.HasIndex(e => new { e.MarketId, e.ScheduleDate }, "UQ_MarketSchedules_MarketID_ScheduleDate").IsUnique();

            entity.Property(e => e.MarketScheduleId).HasColumnName("MarketScheduleID");
            entity.Property(e => e.MarketId).HasColumnName("MarketID");
        });

        modelBuilder.Entity<Member>(entity =>
        {
            entity.Property(e => e.MemberId).HasColumnName("MemberID");
            entity.Property(e => e.AccountId).HasColumnName("AccountID");
            entity.Property(e => e.CreatedTime)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Name).HasMaxLength(50);
            entity.Property(e => e.NickName).HasMaxLength(50);
            entity.Property(e => e.Phone)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.ProfileImage).HasMaxLength(255);
            entity.Property(e => e.RoleId).HasColumnName("RoleID");
        });

        modelBuilder.Entity<Notification>(entity =>
        {
            entity.Property(e => e.NotificationId).HasColumnName("NotificationID");
            entity.Property(e => e.AccountId).HasColumnName("AccountID");
            entity.Property(e => e.Content).HasMaxLength(500);
            entity.Property(e => e.CreatedTime)
                .HasDefaultValueSql("(getdate())", "DF_Notifications_CreatedTime")
                .HasColumnType("datetime");
            entity.Property(e => e.MarketId).HasColumnName("MarketID");
            entity.Property(e => e.ScheduledTime).HasColumnType("datetime");
            entity.Property(e => e.SendTime).HasColumnType("datetime");
            entity.Property(e => e.Title).HasMaxLength(100);
            entity.Property(e => e.VendorId).HasColumnName("VendorID");
            entity.Property(e => e.VendorAnnouncementId).HasColumnName("VendorAnnouncementID");
        });

        modelBuilder.Entity<MemberBrandFollow>(entity =>
        {
            entity.HasKey(e => new { e.MemberId, e.VendorId });

            entity.HasIndex(e => e.VendorId, "IX_MemberBrandFollows_VendorID");

            entity.Property(e => e.MemberId).HasColumnName("MemberID");
            entity.Property(e => e.VendorId).HasColumnName("VendorID");
            entity.Property(e => e.CreatedTime)
                .HasDefaultValueSql("(getdate())", "DF_MemberBrandFollows_CreatedTime")
                .HasColumnType("datetime");
        });

        modelBuilder.Entity<MemberMarketFavorite>(entity =>
        {
            entity.HasKey(e => new { e.MemberId, e.MarketId });

            entity.HasIndex(e => e.MarketId, "IX_MemberMarketFavorites_MarketID");

            entity.Property(e => e.MemberId).HasColumnName("MemberID");
            entity.Property(e => e.MarketId).HasColumnName("MarketID");
            entity.Property(e => e.CreatedTime)
                .HasDefaultValueSql("(getdate())", "DF_MemberMarketFavorites_CreatedTime")
                .HasColumnType("datetime");
        });

        modelBuilder.Entity<Notification>(entity =>
        {
            entity.HasIndex(e => new { e.AccountId, e.IsRead }, "IX_Notifications_AccountID");

            entity.Property(e => e.NotificationId).HasColumnName("NotificationID");
            entity.Property(e => e.AccountId).HasColumnName("AccountID");
            entity.Property(e => e.Content).HasMaxLength(500);
            entity.Property(e => e.CreatedTime)
                .HasDefaultValueSql("(getdate())", "DF_Notifications_CreatedTime")
                .HasColumnType("datetime");
            entity.Property(e => e.MarketId).HasColumnName("MarketID");
            entity.Property(e => e.ScheduledTime).HasColumnType("datetime");
            entity.Property(e => e.SendTime).HasColumnType("datetime");
            entity.Property(e => e.Title).HasMaxLength(100);
            entity.Property(e => e.VendorId).HasColumnName("VendorID");
        });

        modelBuilder.Entity<Organizer>(entity =>
        {
            entity.Property(e => e.OrganizerId).HasColumnName("OrganizerID");
            entity.Property(e => e.AccountId).HasColumnName("AccountID");
            entity.Property(e => e.ContactName).HasMaxLength(50);
            entity.Property(e => e.ContactPhone)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.CreatedTime)
                .HasDefaultValueSql("(getdate())", "DF_Organizers_CreatedTime")
                .HasColumnType("datetime");
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.LogoImage)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.OrganizerName).HasMaxLength(100);
            entity.Property(e => e.OrganizerWeb)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.RoleId).HasColumnName("RoleID");
            entity.Property(e => e.TaxId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("TaxID");
        });

        modelBuilder.Entity<OrganizerRecord>(entity =>
        {
            entity.HasKey(e => e.OrganizerRecordId).HasName("PK_OrganizerHistory");

            entity.Property(e => e.OrganizerRecordId).HasColumnName("OrganizerRecordID");
            entity.Property(e => e.BlackListedReason).HasMaxLength(300);
            entity.Property(e => e.CreatedTime)
                .HasDefaultValueSql("(getdate())", "DF_OrganizerHistory_CreatedTime")
                .HasColumnType("datetime");
            entity.Property(e => e.MarketId).HasColumnName("MarketID");
            entity.Property(e => e.OrganizerId).HasColumnName("OrganizerID");
            entity.Property(e => e.VendorId).HasColumnName("VendorID");
        });

        modelBuilder.Entity<Payment>(entity =>
        {
            entity.HasIndex(e => e.PaymentNo, "IX_Payments").IsUnique();

            entity.Property(e => e.PaymentId).HasColumnName("PaymentID");
            entity.Property(e => e.Amount).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.ConfirmedStaffId).HasColumnName("ConfirmedStaffID");
            entity.Property(e => e.ConfirmedTime).HasColumnType("datetime");
            entity.Property(e => e.CreatedTime)
                .HasDefaultValueSql("(getdate())", "DF_Payments_CreatedTime")
                .HasColumnType("datetime");
            entity.Property(e => e.PaidTime).HasColumnType("datetime");
            entity.Property(e => e.PaymentNo)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.TransactionNo)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Permission>(entity =>
        {
            entity.Property(e => e.PermissionId).HasColumnName("PermissionID");
            entity.Property(e => e.Description).HasMaxLength(250);
            entity.Property(e => e.PermissionCode)
                .HasMaxLength(6)
                .IsUnicode(false);
            entity.Property(e => e.PermissionName).HasMaxLength(30);
        });

        modelBuilder.Entity<PromotionPlan>(entity =>
        {
            entity.Property(e => e.PromotionPlanId).HasColumnName("PromotionPlanID");
            entity.Property(e => e.CreatedStaffId).HasColumnName("CreatedStaffID");
            entity.Property(e => e.CreatedTime)
                .HasDefaultValueSql("(getdate())", "DF_PromotionPlans_CreatedTime")
                .HasColumnType("datetime");
            entity.Property(e => e.DailyPrice).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.PlanName).HasMaxLength(60);
            entity.Property(e => e.UpdatedTime).HasColumnType("datetime");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.Property(e => e.RoleId).HasColumnName("RoleID");
            entity.Property(e => e.Description).HasMaxLength(250);
            entity.Property(e => e.RoleName).HasMaxLength(10);
        });

        modelBuilder.Entity<RolePermission>(entity =>
        {
            entity.HasKey(e => new { e.RoleId, e.PermissionId });

            entity.Property(e => e.RoleId).HasColumnName("RoleID");
            entity.Property(e => e.PermissionId).HasColumnName("PermissionID");
        });

        modelBuilder.Entity<Staff>(entity =>
        {
            entity.Property(e => e.StaffId).HasColumnName("StaffID");
            entity.Property(e => e.AccountId).HasColumnName("AccountID");
            entity.Property(e => e.CreatedTime)
                .HasDefaultValueSql("(getdate())", "DF_Staffs_CreatedTime")
                .HasColumnType("datetime");
            entity.Property(e => e.Phone)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.RoleId).HasColumnName("RoleID");
            entity.Property(e => e.StaffName).HasMaxLength(50);
        });

        modelBuilder.Entity<SupportTicket>(entity =>
        {
            entity.HasKey(e => e.TicketId);

            entity.HasIndex(e => e.TicketNo, "IX_SupportTickets").IsUnique();

            entity.Property(e => e.TicketId).HasColumnName("TicketID");
            entity.Property(e => e.AccountId).HasColumnName("AccountID");
            entity.Property(e => e.CategoryId).HasColumnName("CategoryID");
            entity.Property(e => e.CreatedTime)
                .HasDefaultValueSql("(getdate())", "DF_SupportTickets_CreatedTime")
                .HasColumnType("datetime");
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.MarketId).HasColumnName("MarketID");
            entity.Property(e => e.Reply).HasMaxLength(1000);
            entity.Property(e => e.StaffId).HasColumnName("StaffID");
            entity.Property(e => e.Subject).HasMaxLength(100);
            entity.Property(e => e.TicketNo)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.UpdatedTime).HasColumnType("datetime");
        });

        modelBuilder.Entity<Vendor>(entity =>
        {
            entity.Property(e => e.VendorId).HasColumnName("VendorID");
            entity.Property(e => e.AccountId).HasColumnName("AccountID");
            entity.Property(e => e.CategoryId).HasColumnName("CategoryID");
            entity.Property(e => e.ContactName).HasMaxLength(50);
            entity.Property(e => e.ContactPhone)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.CreatedTime)
                .HasDefaultValueSql("(getdate())", "DF_Vendors_CreatedTime")
                .HasColumnType("datetime");
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.LogoImage)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.RoleId).HasColumnName("RoleID");
            entity.Property(e => e.TaxId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("TaxID");
            entity.Property(e => e.VendorName).HasMaxLength(100);
            entity.Property(e => e.VendorWeb)
                .HasMaxLength(255)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VendorAnnouncement>(entity =>
        {
            entity.HasIndex(e => new { e.VendorId, e.CreatedTime }, "IX_VendorAnnouncements_VendorID").IsDescending(false, true);

            entity.Property(e => e.VendorAnnouncementId).HasColumnName("VendorAnnouncementID");
            entity.Property(e => e.Content).HasMaxLength(500);
            entity.Property(e => e.CreatedTime)
                .HasDefaultValueSql("(getdate())", "DF_VendorAnnouncements_CreatedTime")
                .HasColumnType("datetime");
            entity.Property(e => e.Title).HasMaxLength(50);
            entity.Property(e => e.VendorId).HasColumnName("VendorID");
        });

        modelBuilder.Entity<VendorApplication>(entity =>
        {
            entity.HasIndex(e => e.ApplicationNo, "IX_VendorApplications").IsUnique();

            entity.Property(e => e.VendorApplicationId).HasColumnName("VendorApplicationID");
            entity.Property(e => e.ApplicationNo)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.BoothNumber).HasMaxLength(20);
            entity.Property(e => e.CategoryId).HasColumnName("CategoryID");
            entity.Property(e => e.CreatedTime)
                .HasDefaultValueSql("(getdate())", "DF_VendorApplications_CreatedTime")
                .HasColumnType("datetime");
            entity.Property(e => e.ElectricityNote).HasMaxLength(300);
            entity.Property(e => e.MarketId).HasColumnName("MarketID");
            entity.Property(e => e.PaymentId).HasColumnName("PaymentID");
            entity.Property(e => e.ProductDescription).HasMaxLength(500);
            entity.Property(e => e.ReviewNote).HasMaxLength(200);
            entity.Property(e => e.ReviewTime).HasColumnType("datetime");
            entity.Property(e => e.SpecialRequest).HasMaxLength(300);
            entity.Property(e => e.UpdatedTime).HasColumnType("datetime");
            entity.Property(e => e.VendorId).HasColumnName("VendorID");
        });

        modelBuilder.Entity<VendorCategory>(entity =>
        {
            entity.HasKey(e => new { e.VendorId, e.CategoryId });

            entity.Property(e => e.VendorId).HasColumnName("VendorID");
            entity.Property(e => e.CategoryId).HasColumnName("CategoryID");
            entity.Property(e => e.CreatedTime)
                .HasDefaultValueSql("(getdate())", "DF_VendorCategories_CreatedTime")
                .HasColumnType("datetime");
        });

        modelBuilder.Entity<VendorDocument>(entity =>
        {
            entity.HasIndex(e => new { e.VendorId, e.DocumentTypeId }, "UX_VendorDocuments_Vendor_Type")
                .IsUnique()
                .HasFilter("([DocumentTypeID] IS NOT NULL)");

            entity.Property(e => e.VendorDocumentId).HasColumnName("VendorDocumentID");
            entity.Property(e => e.CreatedTime)
                .HasDefaultValueSql("(getdate())", "DF_VendorDocuments_CreatedTime")
                .HasColumnType("datetime");
            entity.Property(e => e.DocumentName).HasMaxLength(50);
            entity.Property(e => e.DocumentNo).HasMaxLength(50);
            entity.Property(e => e.DocumentPicture)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.DocumentType).HasMaxLength(50);
            entity.Property(e => e.DocumentTypeId).HasColumnName("DocumentTypeID");
            entity.Property(e => e.ExpiryDate).HasColumnType("datetime");
            entity.Property(e => e.StaffId).HasColumnName("StaffID");
            entity.Property(e => e.VendorId).HasColumnName("VendorID");
        });

        modelBuilder.Entity<VendorEvent>(entity =>
        {
            entity.HasIndex(e => new { e.VendorId, e.EventDate }, "IX_VendorEvents_VendorID_EventDate");

            entity.Property(e => e.VendorEventId).HasColumnName("VendorEventID");
            entity.Property(e => e.Address).HasMaxLength(100);
            entity.Property(e => e.CancelReason).HasMaxLength(100);
            entity.Property(e => e.CancelledTime).HasColumnType("datetime");
            entity.Property(e => e.City).HasMaxLength(10);
            entity.Property(e => e.CreatedTime)
                .HasDefaultValueSql("(getdate())", "DF_VendorEvents_CreatedTime")
                .HasColumnType("datetime");
            entity.Property(e => e.District).HasMaxLength(10);
            entity.Property(e => e.EndTime).HasPrecision(0);
            entity.Property(e => e.Note).HasMaxLength(200);
            entity.Property(e => e.StartTime).HasPrecision(0);
            entity.Property(e => e.Title).HasMaxLength(50);
            entity.Property(e => e.UpdatedTime).HasColumnType("datetime");
            entity.Property(e => e.VendorId).HasColumnName("VendorID");
        });

        modelBuilder.Entity<VendorImage>(entity =>
        {
            entity.HasIndex(e => e.VendorId, "IX_VendorImages_VendorID");

            entity.Property(e => e.VendorImageId).HasColumnName("VendorImageID");
            entity.Property(e => e.CreatedTime)
                .HasDefaultValueSql("(getdate())", "DF_VendorImages_CreatedTime")
                .HasColumnType("datetime");
            entity.Property(e => e.ImageUrl).HasMaxLength(500);
            entity.Property(e => e.VendorId).HasColumnName("VendorID");
        });

        modelBuilder.Entity<VendorMarketAbsence>(entity =>
        {
            entity.HasKey(e => new { e.VendorId, e.MarketId });

            entity.HasIndex(e => e.MarketId, "IX_VendorMarketAbsences_MarketID");

            entity.Property(e => e.VendorId).HasColumnName("VendorID");
            entity.Property(e => e.MarketId).HasColumnName("MarketID");
            entity.Property(e => e.CreatedTime)
                .HasDefaultValueSql("(getdate())", "DF_VendorMarketAbsences_CreatedTime")
                .HasColumnType("datetime");
            entity.Property(e => e.Reason).HasMaxLength(100);
        });

        modelBuilder.Entity<VendorMarketFavorite>(entity =>
        {
            entity.HasKey(e => new { e.VendorId, e.MarketId });

            entity.Property(e => e.VendorId).HasColumnName("VendorID");
            entity.Property(e => e.MarketId).HasColumnName("MarketID");
            entity.Property(e => e.CreatedTime)
                .HasDefaultValueSql("(getdate())", "DF_VendorMarketFavorites_CreatedTime")
                .HasColumnType("datetime");
        });

        modelBuilder.Entity<VendorOrganizerFollow>(entity =>
        {
            entity.HasKey(e => new { e.VendorId, e.OrganizerId });

            entity.Property(e => e.VendorId).HasColumnName("VendorID");
            entity.Property(e => e.OrganizerId).HasColumnName("OrganizerID");
            entity.Property(e => e.CreatedTime)
                .HasDefaultValueSql("(getdate())", "DF_VendorOrganizerFollows_CreatedTime")
                .HasColumnType("datetime");
        });

        modelBuilder.Entity<VendorProduct>(entity =>
        {
            entity.HasKey(e => e.ProductId);

            entity.Property(e => e.ProductId).HasColumnName("ProductID");
            entity.Property(e => e.CreatedTime)
                .HasDefaultValueSql("(getdate())", "DF_VendorProducts_CreatedTime")
                .HasColumnType("datetime");
            entity.Property(e => e.ProductDescription).HasMaxLength(500);
            entity.Property(e => e.ProductName).HasMaxLength(50);
            entity.Property(e => e.ProductPicture)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.UnitPrice).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.VendorId).HasColumnName("VendorID");
        });

        modelBuilder.Entity<VendorRecord>(entity =>
        {
            entity.HasKey(e => e.VendorRecordId).HasName("PK_VendorHistories");

            entity.Property(e => e.VendorRecordId).HasColumnName("VendorRecordID");
            entity.Property(e => e.BlackListedReason).HasMaxLength(300);
            entity.Property(e => e.CreatedTime)
                .HasDefaultValueSql("(getdate())", "DF_VendorHistories_CreatedTime")
                .HasColumnType("datetime");
            entity.Property(e => e.MarketId).HasColumnName("MarketID");
            entity.Property(e => e.VendorId).HasColumnName("VendorID");
            entity.Property(e => e.ViolationRecord).HasMaxLength(250);
        });
        modelBuilder.HasSequence("SeqMarketNo")
            .HasMin(1L)
            .HasMax(99999999L);

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
