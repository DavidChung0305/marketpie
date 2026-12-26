SELECT 'orphan_Organizers_AccountID' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT c.AccountID AS ID FROM dbo.Organizers c LEFT JOIN dbo.Accounts p ON p.AccountID=c.AccountID WHERE c.AccountID IS NOT NULL AND p.AccountID IS NULL) findings
UNION ALL
SELECT 'orphan_Vendors_AccountID' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT c.AccountID AS ID FROM dbo.Vendors c LEFT JOIN dbo.Accounts p ON p.AccountID=c.AccountID WHERE c.AccountID IS NOT NULL AND p.AccountID IS NULL) findings
UNION ALL
SELECT 'orphan_Members_AccountID' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT c.AccountID AS ID FROM dbo.Members c LEFT JOIN dbo.Accounts p ON p.AccountID=c.AccountID WHERE c.AccountID IS NOT NULL AND p.AccountID IS NULL) findings
UNION ALL
SELECT 'orphan_Staffs_AccountID' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT c.AccountID AS ID FROM dbo.Staffs c LEFT JOIN dbo.Accounts p ON p.AccountID=c.AccountID WHERE c.AccountID IS NOT NULL AND p.AccountID IS NULL) findings
UNION ALL
SELECT 'orphan_Organizers_RoleID' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT c.RoleID AS ID FROM dbo.Organizers c LEFT JOIN dbo.Roles p ON p.RoleID=c.RoleID WHERE c.RoleID IS NOT NULL AND p.RoleID IS NULL) findings
UNION ALL
SELECT 'orphan_Vendors_RoleID' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT c.RoleID AS ID FROM dbo.Vendors c LEFT JOIN dbo.Roles p ON p.RoleID=c.RoleID WHERE c.RoleID IS NOT NULL AND p.RoleID IS NULL) findings
UNION ALL
SELECT 'orphan_Members_RoleID' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT c.RoleID AS ID FROM dbo.Members c LEFT JOIN dbo.Roles p ON p.RoleID=c.RoleID WHERE c.RoleID IS NOT NULL AND p.RoleID IS NULL) findings
UNION ALL
SELECT 'orphan_Staffs_RoleID' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT c.RoleID AS ID FROM dbo.Staffs c LEFT JOIN dbo.Roles p ON p.RoleID=c.RoleID WHERE c.RoleID IS NOT NULL AND p.RoleID IS NULL) findings
UNION ALL
SELECT 'orphan_RolePermissions_RoleID' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT c.RoleID AS ID FROM dbo.RolePermissions c LEFT JOIN dbo.Roles p ON p.RoleID=c.RoleID WHERE c.RoleID IS NOT NULL AND p.RoleID IS NULL) findings
UNION ALL
SELECT 'orphan_RolePermissions_PermissionID' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT c.PermissionID AS ID FROM dbo.RolePermissions c LEFT JOIN dbo.Permissions p ON p.PermissionID=c.PermissionID WHERE c.PermissionID IS NOT NULL AND p.PermissionID IS NULL) findings
UNION ALL
SELECT 'orphan_Markets_OrganizerID' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT c.OrganizerID AS ID FROM dbo.Markets c LEFT JOIN dbo.Organizers p ON p.OrganizerID=c.OrganizerID WHERE c.OrganizerID IS NOT NULL AND p.OrganizerID IS NULL) findings
UNION ALL
SELECT 'orphan_ListingPlanPurchases_OrganizerID' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT c.OrganizerID AS ID FROM dbo.ListingPlanPurchases c LEFT JOIN dbo.Organizers p ON p.OrganizerID=c.OrganizerID WHERE c.OrganizerID IS NOT NULL AND p.OrganizerID IS NULL) findings
UNION ALL
SELECT 'orphan_OrganizerRecords_OrganizerID' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT c.OrganizerID AS ID FROM dbo.OrganizerRecords c LEFT JOIN dbo.Organizers p ON p.OrganizerID=c.OrganizerID WHERE c.OrganizerID IS NOT NULL AND p.OrganizerID IS NULL) findings
UNION ALL
SELECT 'orphan_VendorOrganizerFollows_OrganizerID' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT c.OrganizerID AS ID FROM dbo.VendorOrganizerFollows c LEFT JOIN dbo.Organizers p ON p.OrganizerID=c.OrganizerID WHERE c.OrganizerID IS NOT NULL AND p.OrganizerID IS NULL) findings
UNION ALL
SELECT 'orphan_MarketAnnouncements_OrganizerID' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT c.OrganizerID AS ID FROM dbo.MarketAnnouncements c LEFT JOIN dbo.Organizers p ON p.OrganizerID=c.OrganizerID WHERE c.OrganizerID IS NOT NULL AND p.OrganizerID IS NULL) findings
UNION ALL
SELECT 'orphan_VendorApplications_MarketID' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT c.MarketID AS ID FROM dbo.VendorApplications c LEFT JOIN dbo.Markets p ON p.MarketID=c.MarketID WHERE c.MarketID IS NOT NULL AND p.MarketID IS NULL) findings
UNION ALL
SELECT 'orphan_MarketCategories_MarketID' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT c.MarketID AS ID FROM dbo.MarketCategories c LEFT JOIN dbo.Markets p ON p.MarketID=c.MarketID WHERE c.MarketID IS NOT NULL AND p.MarketID IS NULL) findings
UNION ALL
SELECT 'orphan_MarketImages_MarketID' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT c.MarketID AS ID FROM dbo.MarketImages c LEFT JOIN dbo.Markets p ON p.MarketID=c.MarketID WHERE c.MarketID IS NOT NULL AND p.MarketID IS NULL) findings
UNION ALL
SELECT 'orphan_MarketSchedules_MarketID' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT c.MarketID AS ID FROM dbo.MarketSchedules c LEFT JOIN dbo.Markets p ON p.MarketID=c.MarketID WHERE c.MarketID IS NOT NULL AND p.MarketID IS NULL) findings
UNION ALL
SELECT 'orphan_MarketBooths_MarketID' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT c.MarketID AS ID FROM dbo.MarketBooths c LEFT JOIN dbo.Markets p ON p.MarketID=c.MarketID WHERE c.MarketID IS NOT NULL AND p.MarketID IS NULL) findings
UNION ALL
SELECT 'orphan_MarketAnnouncements_MarketID' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT c.MarketID AS ID FROM dbo.MarketAnnouncements c LEFT JOIN dbo.Markets p ON p.MarketID=c.MarketID WHERE c.MarketID IS NOT NULL AND p.MarketID IS NULL) findings
UNION ALL
SELECT 'orphan_MarketChangeRequests_MarketID' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT c.MarketID AS ID FROM dbo.MarketChangeRequests c LEFT JOIN dbo.Markets p ON p.MarketID=c.MarketID WHERE c.MarketID IS NOT NULL AND p.MarketID IS NULL) findings
UNION ALL
SELECT 'orphan_MarketPromotions_MarketID' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT c.MarketID AS ID FROM dbo.MarketPromotions c LEFT JOIN dbo.Markets p ON p.MarketID=c.MarketID WHERE c.MarketID IS NOT NULL AND p.MarketID IS NULL) findings
UNION ALL
SELECT 'orphan_ListingCreditUsages_MarketID' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT c.MarketID AS ID FROM dbo.ListingCreditUsages c LEFT JOIN dbo.Markets p ON p.MarketID=c.MarketID WHERE c.MarketID IS NOT NULL AND p.MarketID IS NULL) findings
UNION ALL
SELECT 'orphan_OrganizerRecords_MarketID' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT c.MarketID AS ID FROM dbo.OrganizerRecords c LEFT JOIN dbo.Markets p ON p.MarketID=c.MarketID WHERE c.MarketID IS NOT NULL AND p.MarketID IS NULL) findings
UNION ALL
SELECT 'orphan_VendorRecords_MarketID' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT c.MarketID AS ID FROM dbo.VendorRecords c LEFT JOIN dbo.Markets p ON p.MarketID=c.MarketID WHERE c.MarketID IS NOT NULL AND p.MarketID IS NULL) findings
UNION ALL
SELECT 'orphan_VendorMarketFavorites_MarketID' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT c.MarketID AS ID FROM dbo.VendorMarketFavorites c LEFT JOIN dbo.Markets p ON p.MarketID=c.MarketID WHERE c.MarketID IS NOT NULL AND p.MarketID IS NULL) findings
UNION ALL
SELECT 'orphan_VendorMarketAbsences_MarketID' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT c.MarketID AS ID FROM dbo.VendorMarketAbsences c LEFT JOIN dbo.Markets p ON p.MarketID=c.MarketID WHERE c.MarketID IS NOT NULL AND p.MarketID IS NULL) findings
UNION ALL
SELECT 'orphan_MemberMarketFavorites_MarketID' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT c.MarketID AS ID FROM dbo.MemberMarketFavorites c LEFT JOIN dbo.Markets p ON p.MarketID=c.MarketID WHERE c.MarketID IS NOT NULL AND p.MarketID IS NULL) findings
UNION ALL
SELECT 'orphan_Notifications_MarketID' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT c.MarketID AS ID FROM dbo.Notifications c LEFT JOIN dbo.Markets p ON p.MarketID=c.MarketID WHERE c.MarketID IS NOT NULL AND p.MarketID IS NULL) findings
UNION ALL
SELECT 'orphan_SupportTickets_MarketID' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT c.MarketID AS ID FROM dbo.SupportTickets c LEFT JOIN dbo.Markets p ON p.MarketID=c.MarketID WHERE c.MarketID IS NOT NULL AND p.MarketID IS NULL) findings
UNION ALL
SELECT 'orphan_VendorApplications_VendorID' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT c.VendorID AS ID FROM dbo.VendorApplications c LEFT JOIN dbo.Vendors p ON p.VendorID=c.VendorID WHERE c.VendorID IS NOT NULL AND p.VendorID IS NULL) findings
UNION ALL
SELECT 'orphan_VendorCategories_VendorID' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT c.VendorID AS ID FROM dbo.VendorCategories c LEFT JOIN dbo.Vendors p ON p.VendorID=c.VendorID WHERE c.VendorID IS NOT NULL AND p.VendorID IS NULL) findings
UNION ALL
SELECT 'orphan_VendorProducts_VendorID' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT c.VendorID AS ID FROM dbo.VendorProducts c LEFT JOIN dbo.Vendors p ON p.VendorID=c.VendorID WHERE c.VendorID IS NOT NULL AND p.VendorID IS NULL) findings
UNION ALL
SELECT 'orphan_VendorDocuments_VendorID' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT c.VendorID AS ID FROM dbo.VendorDocuments c LEFT JOIN dbo.Vendors p ON p.VendorID=c.VendorID WHERE c.VendorID IS NOT NULL AND p.VendorID IS NULL) findings
UNION ALL
SELECT 'orphan_VendorImages_VendorID' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT c.VendorID AS ID FROM dbo.VendorImages c LEFT JOIN dbo.Vendors p ON p.VendorID=c.VendorID WHERE c.VendorID IS NOT NULL AND p.VendorID IS NULL) findings
UNION ALL
SELECT 'orphan_VendorRecords_VendorID' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT c.VendorID AS ID FROM dbo.VendorRecords c LEFT JOIN dbo.Vendors p ON p.VendorID=c.VendorID WHERE c.VendorID IS NOT NULL AND p.VendorID IS NULL) findings
UNION ALL
SELECT 'orphan_OrganizerRecords_VendorID' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT c.VendorID AS ID FROM dbo.OrganizerRecords c LEFT JOIN dbo.Vendors p ON p.VendorID=c.VendorID WHERE c.VendorID IS NOT NULL AND p.VendorID IS NULL) findings
UNION ALL
SELECT 'orphan_VendorEvents_VendorID' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT c.VendorID AS ID FROM dbo.VendorEvents c LEFT JOIN dbo.Vendors p ON p.VendorID=c.VendorID WHERE c.VendorID IS NOT NULL AND p.VendorID IS NULL) findings
UNION ALL
SELECT 'orphan_VendorMarketFavorites_VendorID' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT c.VendorID AS ID FROM dbo.VendorMarketFavorites c LEFT JOIN dbo.Vendors p ON p.VendorID=c.VendorID WHERE c.VendorID IS NOT NULL AND p.VendorID IS NULL) findings
UNION ALL
SELECT 'orphan_VendorOrganizerFollows_VendorID' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT c.VendorID AS ID FROM dbo.VendorOrganizerFollows c LEFT JOIN dbo.Vendors p ON p.VendorID=c.VendorID WHERE c.VendorID IS NOT NULL AND p.VendorID IS NULL) findings
UNION ALL
SELECT 'orphan_VendorMarketAbsences_VendorID' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT c.VendorID AS ID FROM dbo.VendorMarketAbsences c LEFT JOIN dbo.Vendors p ON p.VendorID=c.VendorID WHERE c.VendorID IS NOT NULL AND p.VendorID IS NULL) findings
UNION ALL
SELECT 'orphan_VendorAnnouncements_VendorID' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT c.VendorID AS ID FROM dbo.VendorAnnouncements c LEFT JOIN dbo.Vendors p ON p.VendorID=c.VendorID WHERE c.VendorID IS NOT NULL AND p.VendorID IS NULL) findings
UNION ALL
SELECT 'orphan_MemberBrandFollows_VendorID' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT c.VendorID AS ID FROM dbo.MemberBrandFollows c LEFT JOIN dbo.Vendors p ON p.VendorID=c.VendorID WHERE c.VendorID IS NOT NULL AND p.VendorID IS NULL) findings
UNION ALL
SELECT 'orphan_Notifications_VendorID' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT c.VendorID AS ID FROM dbo.Notifications c LEFT JOIN dbo.Vendors p ON p.VendorID=c.VendorID WHERE c.VendorID IS NOT NULL AND p.VendorID IS NULL) findings
UNION ALL
SELECT 'orphan_MarketCategories_CategoryID' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT c.CategoryID AS ID FROM dbo.MarketCategories c LEFT JOIN dbo.Categories p ON p.CategoryID=c.CategoryID WHERE c.CategoryID IS NOT NULL AND p.CategoryID IS NULL) findings
UNION ALL
SELECT 'orphan_VendorCategories_CategoryID' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT c.CategoryID AS ID FROM dbo.VendorCategories c LEFT JOIN dbo.Categories p ON p.CategoryID=c.CategoryID WHERE c.CategoryID IS NOT NULL AND p.CategoryID IS NULL) findings
UNION ALL
SELECT 'orphan_VendorApplications_CategoryID' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT c.CategoryID AS ID FROM dbo.VendorApplications c LEFT JOIN dbo.Categories p ON p.CategoryID=c.CategoryID WHERE c.CategoryID IS NOT NULL AND p.CategoryID IS NULL) findings
UNION ALL
SELECT 'orphan_CategoryRequiredDocuments_CategoryID' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT c.CategoryID AS ID FROM dbo.CategoryRequiredDocuments c LEFT JOIN dbo.Categories p ON p.CategoryID=c.CategoryID WHERE c.CategoryID IS NOT NULL AND p.CategoryID IS NULL) findings
UNION ALL
SELECT 'orphan_Vendors_CategoryID' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT c.CategoryID AS ID FROM dbo.Vendors c LEFT JOIN dbo.Categories p ON p.CategoryID=c.CategoryID WHERE c.CategoryID IS NOT NULL AND p.CategoryID IS NULL) findings
UNION ALL
SELECT 'orphan_VendorDocuments_DocumentTypeID' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT c.DocumentTypeID AS ID FROM dbo.VendorDocuments c LEFT JOIN dbo.DocumentTypes p ON p.DocumentTypeID=c.DocumentTypeID WHERE c.DocumentTypeID IS NOT NULL AND p.DocumentTypeID IS NULL) findings
UNION ALL
SELECT 'orphan_CategoryRequiredDocuments_DocumentTypeID' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT c.DocumentTypeID AS ID FROM dbo.CategoryRequiredDocuments c LEFT JOIN dbo.DocumentTypes p ON p.DocumentTypeID=c.DocumentTypeID WHERE c.DocumentTypeID IS NOT NULL AND p.DocumentTypeID IS NULL) findings
UNION ALL
SELECT 'orphan_VendorApplications_PaymentID' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT c.PaymentID AS ID FROM dbo.VendorApplications c LEFT JOIN dbo.Payments p ON p.PaymentID=c.PaymentID WHERE c.PaymentID IS NOT NULL AND p.PaymentID IS NULL) findings
UNION ALL
SELECT 'orphan_ListingPlanPurchases_PaymentID' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT c.PaymentID AS ID FROM dbo.ListingPlanPurchases c LEFT JOIN dbo.Payments p ON p.PaymentID=c.PaymentID WHERE c.PaymentID IS NOT NULL AND p.PaymentID IS NULL) findings
UNION ALL
SELECT 'orphan_MarketPromotions_PaymentID' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT c.PaymentID AS ID FROM dbo.MarketPromotions c LEFT JOIN dbo.Payments p ON p.PaymentID=c.PaymentID WHERE c.PaymentID IS NOT NULL AND p.PaymentID IS NULL) findings
UNION ALL
SELECT 'orphan_ListingCreditUsages_PurchaseID' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT c.PurchaseID AS ID FROM dbo.ListingCreditUsages c LEFT JOIN dbo.ListingPlanPurchases p ON p.PurchaseID=c.PurchaseID WHERE c.PurchaseID IS NOT NULL AND p.PurchaseID IS NULL) findings
UNION ALL
SELECT 'orphan_ListingPlanPurchases_ListingPlanID' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT c.ListingPlanID AS ID FROM dbo.ListingPlanPurchases c LEFT JOIN dbo.ListingPlans p ON p.ListingPlanID=c.ListingPlanID WHERE c.ListingPlanID IS NOT NULL AND p.ListingPlanID IS NULL) findings
UNION ALL
SELECT 'orphan_MarketPromotions_PromotionPlanID' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT c.PromotionPlanID AS ID FROM dbo.MarketPromotions c LEFT JOIN dbo.PromotionPlans p ON p.PromotionPlanID=c.PromotionPlanID WHERE c.PromotionPlanID IS NOT NULL AND p.PromotionPlanID IS NULL) findings
UNION ALL
SELECT 'orphan_MarketBooths_VendorApplicationID' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT c.VendorApplicationID AS ID FROM dbo.MarketBooths c LEFT JOIN dbo.VendorApplications p ON p.VendorApplicationID=c.VendorApplicationID WHERE c.VendorApplicationID IS NOT NULL AND p.VendorApplicationID IS NULL) findings
UNION ALL
SELECT 'orphan_Notifications_VendorAnnouncementID' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT c.VendorAnnouncementID AS ID FROM dbo.Notifications c LEFT JOIN dbo.VendorAnnouncements p ON p.VendorAnnouncementID=c.VendorAnnouncementID WHERE c.VendorAnnouncementID IS NOT NULL AND p.VendorAnnouncementID IS NULL) findings
UNION ALL
SELECT 'orphan_Notifications_AccountID' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT c.AccountID AS ID FROM dbo.Notifications c LEFT JOIN dbo.Accounts p ON p.AccountID=c.AccountID WHERE c.AccountID IS NOT NULL AND p.AccountID IS NULL) findings
UNION ALL
SELECT 'orphan_SupportTickets_AccountID' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT c.AccountID AS ID FROM dbo.SupportTickets c LEFT JOIN dbo.Accounts p ON p.AccountID=c.AccountID WHERE c.AccountID IS NOT NULL AND p.AccountID IS NULL) findings
UNION ALL
SELECT 'orphan_LogInLogs_AccountID' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT c.AccountID AS ID FROM dbo.LogInLogs c LEFT JOIN dbo.Accounts p ON p.AccountID=c.AccountID WHERE c.AccountID IS NOT NULL AND p.AccountID IS NULL) findings
UNION ALL
SELECT 'orphan_AccountSuspensions_AccountID' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT c.AccountID AS ID FROM dbo.AccountSuspensions c LEFT JOIN dbo.Accounts p ON p.AccountID=c.AccountID WHERE c.AccountID IS NOT NULL AND p.AccountID IS NULL) findings
UNION ALL
SELECT 'orphan_MemberBrandFollows_MemberID' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT c.MemberID AS ID FROM dbo.MemberBrandFollows c LEFT JOIN dbo.Members p ON p.MemberID=c.MemberID WHERE c.MemberID IS NOT NULL AND p.MemberID IS NULL) findings
UNION ALL
SELECT 'orphan_MemberMarketFavorites_MemberID' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT c.MemberID AS ID FROM dbo.MemberMarketFavorites c LEFT JOIN dbo.Members p ON p.MemberID=c.MemberID WHERE c.MemberID IS NOT NULL AND p.MemberID IS NULL) findings
UNION ALL
SELECT 'orphan_Categories_CreatedStaffID' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT c.CreatedStaffID AS ID FROM dbo.Categories c LEFT JOIN dbo.Staffs p ON p.StaffID=c.CreatedStaffID WHERE c.CreatedStaffID IS NOT NULL AND p.StaffID IS NULL) findings
UNION ALL
SELECT 'orphan_ListingPlans_CreatedStaffID' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT c.CreatedStaffID AS ID FROM dbo.ListingPlans c LEFT JOIN dbo.Staffs p ON p.StaffID=c.CreatedStaffID WHERE c.CreatedStaffID IS NOT NULL AND p.StaffID IS NULL) findings
UNION ALL
SELECT 'orphan_PromotionPlans_CreatedStaffID' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT c.CreatedStaffID AS ID FROM dbo.PromotionPlans c LEFT JOIN dbo.Staffs p ON p.StaffID=c.CreatedStaffID WHERE c.CreatedStaffID IS NOT NULL AND p.StaffID IS NULL) findings
UNION ALL
SELECT 'orphan_SystemAnnouncements_CreatedStaffID' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT c.CreatedStaffID AS ID FROM dbo.SystemAnnouncements c LEFT JOIN dbo.Staffs p ON p.StaffID=c.CreatedStaffID WHERE c.CreatedStaffID IS NOT NULL AND p.StaffID IS NULL) findings
UNION ALL
SELECT 'orphan_AccountSuspensions_StaffID' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT c.StaffID AS ID FROM dbo.AccountSuspensions c LEFT JOIN dbo.Staffs p ON p.StaffID=c.StaffID WHERE c.StaffID IS NOT NULL AND p.StaffID IS NULL) findings
UNION ALL
SELECT 'orphan_VendorDocuments_StaffID' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT c.StaffID AS ID FROM dbo.VendorDocuments c LEFT JOIN dbo.Staffs p ON p.StaffID=c.StaffID WHERE c.StaffID IS NOT NULL AND p.StaffID IS NULL) findings
UNION ALL
SELECT 'orphan_SupportTickets_StaffID' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT c.StaffID AS ID FROM dbo.SupportTickets c LEFT JOIN dbo.Staffs p ON p.StaffID=c.StaffID WHERE c.StaffID IS NOT NULL AND p.StaffID IS NULL) findings
UNION ALL
SELECT 'orphan_Payments_ConfirmedStaffID' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT c.ConfirmedStaffID AS ID FROM dbo.Payments c LEFT JOIN dbo.Staffs p ON p.StaffID=c.ConfirmedStaffID WHERE c.ConfirmedStaffID IS NOT NULL AND p.StaffID IS NULL) findings
UNION ALL
SELECT 'orphan_Markets_ReviewedBy' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT c.ReviewedBy AS ID FROM dbo.Markets c LEFT JOIN dbo.Staffs p ON p.StaffID=c.ReviewedBy WHERE c.ReviewedBy IS NOT NULL AND p.StaffID IS NULL) findings
UNION ALL
SELECT 'orphan_MarketChangeRequests_ProcessedBy' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT c.ProcessedBy AS ID FROM dbo.MarketChangeRequests c LEFT JOIN dbo.Staffs p ON p.StaffID=c.ProcessedBy WHERE c.ProcessedBy IS NOT NULL AND p.StaffID IS NULL) findings
UNION ALL
SELECT 'credit_wrong_owner' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT u.CreditUsageID AS ID FROM ListingCreditUsages u JOIN Markets m ON m.MarketID=u.MarketID JOIN ListingPlanPurchases p ON p.PurchaseID=u.PurchaseID WHERE m.OrganizerID<>p.OrganizerID) findings
UNION ALL
SELECT 'credit_bad_payment' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT u.CreditUsageID AS ID FROM ListingCreditUsages u JOIN ListingPlanPurchases l ON l.PurchaseID=u.PurchaseID LEFT JOIN Payments p ON p.PaymentID=l.PaymentID WHERE ISNULL(p.PaymentStatus,-1)<>1 OR p.PaymentType<>3 OR u.UsedTime<l.StartDate OR u.UsedTime>=DATEADD(day,1,CAST(l.ExpireDate AS date))) findings
UNION ALL
SELECT 'credit_return_before_use' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT CreditUsageID AS ID FROM ListingCreditUsages WHERE ReturnedTime<UsedTime) findings
UNION ALL
SELECT 'credit_state' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT m.MarketID AS ID FROM Markets m WHERE (m.ReviewStatus IN (1,2,3) AND (SELECT COUNT(*) FROM ListingCreditUsages u WHERE u.MarketID=m.MarketID AND u.ReturnedTime IS NULL)<>1) OR (m.ReviewStatus IN (0,4) AND EXISTS(SELECT 1 FROM ListingCreditUsages u WHERE u.MarketID=m.MarketID AND u.ReturnedTime IS NULL))) findings
UNION ALL
SELECT 'credit_excess' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT p.PurchaseID AS ID FROM ListingPlanPurchases p JOIN ListingPlans l ON l.ListingPlanID=p.ListingPlanID WHERE (SELECT COUNT(*) FROM ListingCreditUsages u WHERE u.PurchaseID=p.PurchaseID AND u.ReturnedTime IS NULL)>l.ListingQuota) findings
UNION ALL
SELECT 'purchase_bad_payment' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT l.PurchaseID AS ID FROM ListingPlanPurchases l JOIN Payments p ON p.PaymentID=l.PaymentID WHERE p.PaymentType<>3 OR p.PaymentStatus<>1 OR p.Amount<>l.PurchasePrice OR p.PaidTime>l.PurchasedTime OR l.StartDate>l.ExpireDate) findings
UNION ALL
SELECT 'app_bad_payment' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT a.VendorApplicationID AS ID FROM VendorApplications a JOIN Payments p ON p.PaymentID=a.PaymentID JOIN Markets m ON m.MarketID=a.MarketID WHERE p.PaymentType<>1 OR p.Amount<>m.BoothFee OR (p.PaymentStatus IN (1,2) AND a.ReviewStatus<>1) OR p.PaidTime<a.ReviewTime) findings
UNION ALL
SELECT 'app_category' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT a.VendorApplicationID AS ID FROM VendorApplications a WHERE NOT EXISTS(SELECT 1 FROM MarketCategories c WHERE c.MarketID=a.MarketID AND c.CategoryID=a.CategoryID) OR NOT EXISTS(SELECT 1 FROM VendorCategories c WHERE c.VendorID=a.VendorID AND c.CategoryID=a.CategoryID)) findings
UNION ALL
SELECT 'app_dates' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT a.VendorApplicationID AS ID FROM VendorApplications a JOIN Markets m ON m.MarketID=a.MarketID JOIN Vendors v ON v.VendorID=a.VendorID WHERE m.ReviewStatus<>3 OR a.CreatedTime<CAST(m.ApplicationStartDate AS date) OR a.CreatedTime>=DATEADD(day,1,CAST(m.ApplicationEndDate AS date)) OR a.CreatedTime<m.ReviewedTime OR a.CreatedTime<v.CreatedTime OR a.ReviewTime<a.CreatedTime) findings
UNION ALL
SELECT 'app_duplicates' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT MIN(VendorApplicationID) AS ID FROM VendorApplications WHERE ReviewStatus<>3 GROUP BY VendorID,MarketID HAVING COUNT(*)>1) findings
UNION ALL
SELECT 'app_payment_shared' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT MIN(VendorApplicationID) AS ID FROM VendorApplications WHERE PaymentID IS NOT NULL GROUP BY PaymentID HAVING COUNT(*)>1) findings
UNION ALL
SELECT 'app_review_fields' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT VendorApplicationID AS ID FROM VendorApplications WHERE ReviewStatus NOT IN (0,1,2,3) OR (ReviewStatus=0 AND ReviewTime IS NOT NULL) OR (ReviewStatus<>0 AND ReviewTime IS NULL) OR (ReviewStatus=2 AND NULLIF(ReviewNote,'') IS NULL)) findings
UNION ALL
SELECT 'snapshot_missing' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT VendorApplicationID AS ID FROM VendorApplications WHERE SubmittedSnapshot IS NULL OR ISJSON(SubmittedSnapshot)<>1) findings
UNION ALL
SELECT 'snapshot_brand' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT a.VendorApplicationID AS ID FROM VendorApplications a JOIN Vendors v ON v.VendorID=a.VendorID WHERE JSON_VALUE(a.SubmittedSnapshot,'$.brand')<>v.VendorName) findings
UNION ALL
SELECT 'snapshot_required_document' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT a.VendorApplicationID AS ID FROM VendorApplications a CROSS APPLY OPENJSON(a.SubmittedSnapshot,'$.documents') WITH (documentTypeId int '$.documentTypeId',isRequired bit '$.isRequired',status varchar(20) '$.status') j WHERE j.isRequired=1 AND (j.status<>'uploaded' OR NOT EXISTS(SELECT 1 FROM OPENJSON(a.SubmittedSnapshot,'$.fileKeys') k WHERE TRY_CONVERT(int,k.[key])=j.documentTypeId))) findings
UNION ALL
SELECT 'snapshot_photo_count' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT a.VendorApplicationID AS ID FROM VendorApplications a WHERE (SELECT COUNT(*) FROM OPENJSON(a.SubmittedSnapshot,'$.photos'))<3 OR (SELECT COUNT(*) FROM OPENJSON(a.SubmittedSnapshot,'$.products'))<1) findings
UNION ALL
SELECT 'booth_wrong_assignment' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT b.MarketBoothID AS ID FROM MarketBooths b JOIN VendorApplications a ON a.VendorApplicationID=b.VendorApplicationID LEFT JOIN Payments p ON p.PaymentID=a.PaymentID WHERE b.MarketID<>a.MarketID OR b.BoothNumber<>ISNULL(a.BoothNumber,'') OR a.ReviewStatus<>1 OR ISNULL(p.PaymentStatus,-1)<>1) findings
UNION ALL
SELECT 'booth_unsynced' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT a.VendorApplicationID AS ID FROM VendorApplications a WHERE NULLIF(a.BoothNumber,'') IS NOT NULL AND NOT EXISTS(SELECT 1 FROM MarketBooths b WHERE b.MarketID=a.MarketID AND b.BoothNumber=a.BoothNumber AND b.VendorApplicationID=a.VendorApplicationID)) findings
UNION ALL
SELECT 'booth_duplicate' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT MIN(MarketBoothID) AS ID FROM MarketBooths WHERE VendorApplicationID IS NOT NULL GROUP BY VendorApplicationID HAVING COUNT(*)>1) findings
UNION ALL
SELECT 'booth_count' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT m.MarketID AS ID FROM Markets m WHERE (SELECT COUNT(*) FROM MarketBooths b WHERE b.MarketID=m.MarketID)<>m.BoothLimit) findings
UNION ALL
SELECT 'booth_capacity' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT m.MarketID AS ID FROM Markets m WHERE (SELECT COUNT(*) FROM VendorApplications a WHERE a.MarketID=m.MarketID AND a.ReviewStatus=1 AND NOT EXISTS(SELECT 1 FROM Payments p WHERE p.PaymentID=a.PaymentID AND p.PaymentStatus=2))>m.BoothLimit) findings
UNION ALL
SELECT 'published_unassigned' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT a.VendorApplicationID AS ID FROM VendorApplications a JOIN Markets m ON m.MarketID=a.MarketID JOIN Payments p ON p.PaymentID=a.PaymentID WHERE m.BoothAssignmentPublishedAt IS NOT NULL AND a.ReviewStatus=1 AND p.PaymentStatus=1 AND (NULLIF(a.BoothNumber,'') IS NULL OR p.PaidTime>m.BoothAssignmentPublishedAt)) findings
UNION ALL
SELECT 'published_time' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT MarketID AS ID FROM Markets WHERE BoothAssignmentPublishedAt IS NOT NULL AND (BoothAssignmentStartedAt IS NULL OR BoothAssignmentPublishedAt<BoothAssignmentStartedAt OR BoothLayoutUrl IS NULL)) findings
UNION ALL
SELECT 'schedule_dates' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT s.MarketScheduleID AS ID FROM MarketSchedules s JOIN Markets m ON m.MarketID=s.MarketID WHERE s.ScheduleDate<CAST(m.StartDate AS date) OR s.ScheduleDate>CAST(m.EndDate AS date) OR s.StartTime>=s.EndTime) findings
UNION ALL
SELECT 'schedule_days' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT m.MarketID AS ID FROM Markets m WHERE (SELECT COUNT(*) FROM MarketSchedules s WHERE s.MarketID=m.MarketID)<>DATEDIFF(day,m.StartDate,m.EndDate)+1) findings
UNION ALL
SELECT 'market_dates' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT MarketID AS ID FROM Markets WHERE StartDate>EndDate OR ApplicationStartDate>ApplicationEndDate OR CAST(ApplicationEndDate AS date)>CAST(StartDate AS date) OR ReviewedTime<SubmittedTime OR SubmittedTime<CreatedTime) findings
UNION ALL
SELECT 'market_states' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT MarketID AS ID FROM Markets WHERE (Status<>0 AND ReviewStatus<>3) OR (ReviewStatus=2 AND (CorrectionDeadline IS NULL OR ReviewNote IS NULL)) OR (ReviewStatus=4 AND ReviewNote IS NULL) OR (ReviewStatus=0 AND (SubmittedTime IS NOT NULL OR ReviewedTime IS NOT NULL))) findings
UNION ALL
SELECT 'paid_unlinked' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT p.PaymentID AS ID FROM Payments p WHERE p.PaymentStatus IN (1,2) AND NOT EXISTS(SELECT 1 FROM VendorApplications a WHERE a.PaymentID=p.PaymentID) AND NOT EXISTS(SELECT 1 FROM ListingPlanPurchases x WHERE x.PaymentID=p.PaymentID) AND NOT EXISTS(SELECT 1 FROM MarketPromotions x WHERE x.PaymentID=p.PaymentID)) findings
UNION ALL
SELECT 'payment_state' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT PaymentID AS ID FROM Payments WHERE PaymentStatus NOT IN (0,1,2) OR PaymentType NOT IN (1,2,3) OR Amount<0 OR (PaymentStatus IN (1,2) AND PaidTime IS NULL) OR (PaymentStatus=0 AND PaidTime IS NOT NULL) OR PaidTime<CreatedTime) findings
UNION ALL
SELECT 'promotion_amount' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT m.MarketPromotionID AS ID FROM MarketPromotions m JOIN Payments p ON p.PaymentID=m.PaymentID WHERE p.PaymentType<>2 OR p.Amount<>m.TotalAmount OR m.TotalAmount<>(DATEDIFF(day,m.StartDate,m.EndDate)+1)*m.DailyPrice OR m.StartDate>m.EndDate) findings
UNION ALL
SELECT 'announcement_owner' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT a.AnnouncementID AS ID FROM MarketAnnouncements a JOIN Markets m ON m.MarketID=a.MarketID WHERE a.OrganizerID<>m.OrganizerID) findings
UNION ALL
SELECT 'system_announcement_target' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT AnnouncementId AS ID FROM SystemAnnouncements a WHERE (a.TargetType='Market' AND NOT EXISTS(SELECT 1 FROM Markets m WHERE m.MarketID=a.TargetId)) OR (a.TargetType='Brand' AND NOT EXISTS(SELECT 1 FROM Vendors v WHERE v.VendorID=a.TargetId))) findings
UNION ALL
SELECT 'suspension_state' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT a.AccountID AS ID FROM Accounts a WHERE (a.Status=1 AND NOT EXISTS(SELECT 1 FROM AccountSuspensions s WHERE s.AccountID=a.AccountID AND s.IsActive=1 AND s.StartTime<=GETDATE() AND (s.EndTime IS NULL OR s.EndTime>GETDATE()))) OR (a.Status=0 AND EXISTS(SELECT 1 FROM AccountSuspensions s WHERE s.AccountID=a.AccountID AND s.IsActive=1 AND s.StartTime<=GETDATE() AND (s.EndTime IS NULL OR s.EndTime>GETDATE())))) findings
UNION ALL
SELECT 'vendor_incomplete' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT v.VendorID AS ID FROM Vendors v WHERE NULLIF(v.VendorName,'') IS NULL OR NULLIF(v.Description,'') IS NULL OR NULLIF(v.LogoImage,'') IS NULL OR NOT EXISTS(SELECT 1 FROM VendorProducts p WHERE p.VendorID=v.VendorID) OR (SELECT COUNT(*) FROM VendorImages i WHERE i.VendorID=v.VendorID)<3) findings
UNION ALL
SELECT 'document_owner_key' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT VendorDocumentID AS ID FROM VendorDocuments WHERE DocumentPicture NOT LIKE CAST(VendorID AS varchar)+'/%' OR DocumentTypeID IS NULL OR (DocumentTypeID=1 AND NULLIF(DocumentNo,'') IS NULL)) findings
UNION ALL
SELECT 'absence_without_participation' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT v.VendorID AS ID FROM VendorMarketAbsences v WHERE NOT EXISTS(SELECT 1 FROM VendorApplications a JOIN Payments p ON p.PaymentID=a.PaymentID WHERE a.VendorID=v.VendorID AND a.MarketID=v.MarketID AND a.ReviewStatus=1 AND p.PaymentStatus=1)) findings
UNION ALL
SELECT 'vendor_record_without_participation' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT v.VendorRecordID AS ID FROM VendorRecords v WHERE NOT EXISTS(SELECT 1 FROM VendorApplications a JOIN Payments p ON p.PaymentID=a.PaymentID JOIN Markets m ON m.MarketID=a.MarketID WHERE a.VendorID=v.VendorID AND a.MarketID=v.MarketID AND a.ReviewStatus=1 AND p.PaymentStatus=1 AND m.EndDate<v.CreatedTime)) findings
UNION ALL
SELECT 'organizer_record_owner' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT r.OrganizerRecordID AS ID FROM OrganizerRecords r JOIN Markets m ON m.MarketID=r.MarketID WHERE m.OrganizerID<>r.OrganizerID OR NOT EXISTS(SELECT 1 FROM VendorApplications a WHERE a.MarketID=r.MarketID AND a.VendorID=r.VendorID AND a.ReviewStatus=1)) findings
UNION ALL
SELECT 'account_without_profile' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT a.AccountID AS ID FROM Accounts a WHERE (SELECT COUNT(*) FROM (SELECT AccountID FROM Staffs UNION ALL SELECT AccountID FROM Organizers UNION ALL SELECT AccountID FROM Vendors UNION ALL SELECT AccountID FROM Members) x WHERE x.AccountID=a.AccountID)<>1) findings
UNION ALL
SELECT 'profile_role' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT VendorID AS ID FROM Vendors WHERE RoleID<>6 UNION ALL SELECT OrganizerID AS ID FROM Organizers WHERE RoleID<>5 UNION ALL SELECT MemberID AS ID FROM Members WHERE RoleID<>7 UNION ALL SELECT StaffID AS ID FROM Staffs WHERE RoleID NOT IN (1,2,3,4)) findings
UNION ALL
SELECT 'live_demo_already_applied' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(ID AS nvarchar(max)), ',') AS IDs FROM (SELECT VendorApplicationID AS ID FROM VendorApplications WHERE MarketID=1038 AND VendorID=9 AND ReviewStatus<>3) findings
UNION ALL
SELECT 'market_number_format' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(MarketID AS nvarchar(max)), ',') AS IDs FROM Markets WHERE DATALENGTH(MarketNo)<>11 OR LEFT(MarketNo,3) COLLATE Latin1_General_BIN2<>'MKT' OR SUBSTRING(MarketNo,4,8) COLLATE Latin1_General_BIN2 LIKE '%[^0-9]%' OR TRY_CONVERT(bigint,SUBSTRING(MarketNo,4,8)) NOT BETWEEN 1 AND 99999999
UNION ALL
SELECT 'market_number_sequence' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(MarketID AS nvarchar(max)), ',') AS IDs FROM Markets WHERE NOT EXISTS(SELECT 1 FROM sys.sequences WHERE object_id=OBJECT_ID('dbo.SeqMarketNo')) OR TRY_CONVERT(bigint,SUBSTRING(MarketNo,4,8))>(SELECT CAST(current_value AS bigint) FROM sys.sequences WHERE object_id=OBJECT_ID('dbo.SeqMarketNo'))
UNION ALL
SELECT 'market_number_original' AS CheckName, COUNT_BIG(*) AS Failures, STRING_AGG(CAST(m.MarketID AS nvarchar(max)), ',') AS IDs FROM Markets m JOIN (VALUES (1038,'MKT00000078'),(1039,'MKT00000079'),(1040,'MKT00000080'),(1041,'MKT00000081'),(1042,'MKT00000082')) original(MarketID,MarketNo) ON original.MarketID=m.MarketID WHERE m.MarketNo<>original.MarketNo;

