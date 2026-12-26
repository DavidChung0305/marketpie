-- ※ 僅供測試，不要在正式資料庫執行
-- 「我的申請」歷史紀錄的測試資料：幫測試攤商建立 6 場測試市集與各一筆報名，涵蓋每一種狀態
--   進行中：待繳費（市集還沒辦）
--   歷史紀錄：已參加、已退款、未通過、未完成（市集結束時還在待審核）、市集已下架
--   其中「未完成」那場的 Markets.Status 還是 1 已上架，用來測「只看結束日也算結束」
-- 攤商預設是 VendorID 7「測試用」，其他電腦請改 @vendorId；分類用名稱查 ID
-- 可重複執行：每次執行都會依今天重設市集日期，並重建這幾場市集的報名與付款
USE marketpiedb;
GO

SET NOCOUNT ON;
BEGIN TRANSACTION;

DECLARE @vendorId int = 7;
DECLARE @today datetime = CAST(CAST(GETDATE() AS date) AS datetime);
DECLARE @categoryId int = (SELECT CategoryID FROM dbo.Categories WHERE CategoryName = N'其他手作設計');

-- 市集：MarketNo、名稱、Status、開始日距今天幾天
DECLARE @markets TABLE (MarketNo varchar(20), MarketName nvarchar(60), Status int, StartOffset int);
INSERT INTO @markets VALUES
    ('MKTTESTHIS1', N'歷史測試｜待繳費市集',   1,  20),
    ('MKTTESTHIS2', N'歷史測試｜已參加市集',   3, -40),
    ('MKTTESTHIS3', N'歷史測試｜已退款市集',   3, -30),
    ('MKTTESTHIS4', N'歷史測試｜未通過市集',   3, -60),
    ('MKTTESTHIS5', N'歷史測試｜未完成市集',   1, -10),
    ('MKTTESTHIS6', N'歷史測試｜強制下架市集', 4,  15);

INSERT INTO dbo.Markets
    (MarketNo, OrganizerID, MarketName, Description, ContactEmail,
     StartDate, EndDate, ApplicationStartDate, ApplicationEndDate,
     City, District, Address, Status, ReviewStatus, BoothFee, BoothLimit, RecruitmentRequirements)
SELECT t.MarketNo, 1, t.MarketName, N'「我的申請」歷史紀錄測試用的市集', N'test@marketpie.com',
       @today, @today, @today, @today,
       N'臺北市', N'中正區', N'測試路 2 號', t.Status, 3, 600, 10, N'測試用，無招募條件。'
FROM @markets t
WHERE NOT EXISTS (SELECT 1 FROM dbo.Markets m WHERE m.MarketNo = t.MarketNo);

-- 每次執行都依今天重設日期：市集辦 2 天，報名期間在開始日前 30～10 天
UPDATE m
SET MarketName = t.MarketName, Status = t.Status, ReviewStatus = 3,
    StartDate = DATEADD(day, t.StartOffset, @today),
    EndDate = DATEADD(day, t.StartOffset + 1, @today),
    ApplicationStartDate = DATEADD(day, t.StartOffset - 30, @today),
    ApplicationEndDate = DATEADD(day, t.StartOffset - 10, @today)
FROM dbo.Markets m
JOIN @markets t ON t.MarketNo = m.MarketNo;

-- 清掉上次建立的報名與付款
DELETE a FROM dbo.VendorApplications a
JOIN dbo.Markets m ON m.MarketID = a.MarketID
WHERE m.MarketNo LIKE 'MKTTESTHIS%';
DELETE FROM dbo.Payments WHERE PaymentNo LIKE 'PAYTESTHIS%';

-- 付款：PaymentType 3 攤位費、PaymentMethod 1 信用卡；PaymentStatus 0 未付款 1 已付款 2 已退款
INSERT INTO dbo.Payments (PaymentNo, Amount, PaymentType, PaymentMethod, PaymentStatus, PaidTime, CreatedTime)
VALUES
    ('PAYTESTHIS2', 600, 3, 1, 1, DATEADD(day, -60, @today), DATEADD(day, -60, @today)),
    ('PAYTESTHIS3', 600, 3, 1, 2, DATEADD(day, -50, @today), DATEADD(day, -50, @today)),
    ('PAYTESTHIS6', 600, 3, 1, 0, NULL, DATEADD(day, -5, @today));

-- 報名：ReviewStatus 0 待審核 1 通過 2 未通過
INSERT INTO dbo.VendorApplications
    (ApplicationNo, MarketID, VendorID, CategoryID, ProductDescription, NeedElectricity,
     BoothNumber, ReviewNote, ReviewStatus, ReviewTime, IsRead, PaymentID, CreatedTime)
SELECT 'APPTESTHIS' + RIGHT(m.MarketNo, 1), m.MarketID, @vendorId, @categoryId,
       N'手作皮革小物與布包（測試資料）', 0,
       r.BoothNumber, r.ReviewNote, r.ReviewStatus,
       CASE WHEN r.ReviewStatus = 0 THEN NULL ELSE DATEADD(day, -5, m.ApplicationEndDate) END,
       0, p.PaymentID, DATEADD(day, -15, m.ApplicationEndDate)
FROM dbo.Markets m
JOIN (VALUES
    ('MKTTESTHIS1', 1, NULL,  NULL),
    ('MKTTESTHIS2', 1, 'A12', NULL),
    ('MKTTESTHIS3', 1, NULL,  NULL),
    ('MKTTESTHIS4', 2, NULL,  N'本次手作類名額已滿，歡迎報名下一場。'),
    ('MKTTESTHIS5', 0, NULL,  NULL),
    ('MKTTESTHIS6', 1, NULL,  NULL)
) r (MarketNo, ReviewStatus, BoothNumber, ReviewNote) ON r.MarketNo = m.MarketNo
LEFT JOIN dbo.Payments p ON p.PaymentNo = 'PAYTESTHIS' + RIGHT(m.MarketNo, 1);

COMMIT TRANSACTION;

SELECT a.VendorApplicationID, a.ApplicationNo, m.MarketName, m.Status, m.EndDate, a.ReviewStatus, p.PaymentStatus
FROM dbo.VendorApplications a
JOIN dbo.Markets m ON m.MarketID = a.MarketID
LEFT JOIN dbo.Payments p ON p.PaymentID = a.PaymentID
WHERE m.MarketNo LIKE 'MKTTESTHIS%'
ORDER BY m.MarketNo;
GO
