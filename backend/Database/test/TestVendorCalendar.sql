-- ※ 僅供測試，不要在正式資料庫執行
-- 攤商行事曆、公告與會員通知的測試資料（需先執行 20261015_AddVendorCalendar.sql）
--   1. 測試會員：member.calendar@marketpie.local／test1234（種子會員的密碼不能登入）
--   2. 測試市集「行事曆測試｜週末市集」：下週六、日兩天，每天 10:00–17:00，
--      測試攤商報名通過且已付款，用來測平台場次與臨時不出攤
--   3. 測試會員追蹤測試攤商
-- 攤商預設是 VendorID 7，其他電腦請改 @vendorId；分類用名稱查 ID
-- 可重複執行：每次都依今天重設市集日期，清掉這場的不出攤紀錄與測試會員的通知；攤商自填的行程與公告不動
USE marketpiedb;
GO

SET NOCOUNT ON;
BEGIN TRANSACTION;

DECLARE @vendorId int = 7;
DECLARE @today datetime = CAST(CAST(GETDATE() AS date) AS datetime);
-- 這週六（今天是週六就是今天）：2000-01-01 是週六，用它算，不受 DATEFIRST 設定影響
DECLARE @saturday datetime = DATEADD(day, (7 - DATEDIFF(day, '20000101', @today) % 7) % 7, @today);
DECLARE @categoryId int = (SELECT CategoryID FROM dbo.Categories WHERE CategoryName = N'其他手作設計');

-- 1. 測試會員（Status 0 正常、RoleID 7 一般會員）
IF NOT EXISTS (SELECT 1 FROM dbo.Accounts WHERE AccountEmail = 'member.calendar@marketpie.local')
    INSERT INTO dbo.Accounts (AccountEmail, Password, Status, CreatedTime)
    VALUES ('member.calendar@marketpie.local', 'test1234', 0, GETDATE());

DECLARE @accountId int = (SELECT AccountID FROM dbo.Accounts WHERE AccountEmail = 'member.calendar@marketpie.local');
UPDATE dbo.Accounts SET Password = 'test1234', Status = 0 WHERE AccountID = @accountId;

IF NOT EXISTS (SELECT 1 FROM dbo.Members WHERE AccountID = @accountId)
    INSERT INTO dbo.Members (AccountID, RoleID, Name, NickName, CreatedTime)
    VALUES (@accountId, 7, N'行事曆測試會員', N'測試會員', GETDATE());

DECLARE @memberId int = (SELECT MemberID FROM dbo.Members WHERE AccountID = @accountId);

-- 2. 測試市集
IF NOT EXISTS (SELECT 1 FROM dbo.Markets WHERE MarketNo = 'MKTTESTCAL1')
    INSERT INTO dbo.Markets
        (MarketNo, OrganizerID, MarketName, Description, ContactEmail,
         StartDate, EndDate, ApplicationStartDate, ApplicationEndDate,
         City, District, Address, Status, ReviewStatus, BoothFee, BoothLimit, RecruitmentRequirements)
    VALUES ('MKTTESTCAL1', 1, N'行事曆測試｜週末市集', N'攤商行事曆測試用的市集', N'test@marketpie.com',
            @today, @today, @today, @today,
            N'臺北市', N'大安區', N'測試路 7 號', 1, 3, 600, 10, N'測試用，無招募條件。');

DECLARE @marketId int = (SELECT MarketID FROM dbo.Markets WHERE MarketNo = 'MKTTESTCAL1');

UPDATE dbo.Markets
SET Status = 1, ReviewStatus = 3,
    StartDate = DATEADD(day, 7, @saturday), EndDate = DATEADD(day, 8, @saturday),
    ApplicationStartDate = DATEADD(day, -20, @today), ApplicationEndDate = DATEADD(day, -1, @today)
WHERE MarketID = @marketId;

DELETE FROM dbo.MarketSchedules WHERE MarketID = @marketId;
INSERT INTO dbo.MarketSchedules (MarketID, ScheduleDate, StartTime, EndTime)
VALUES (@marketId, CAST(DATEADD(day, 7, @saturday) AS date), '10:00', '17:00'),
       (@marketId, CAST(DATEADD(day, 8, @saturday) AS date), '10:00', '17:00');

-- 報名通過且已付款（PaymentType 3 攤位費、PaymentStatus 1 已付款）
DELETE FROM dbo.VendorApplications WHERE MarketID = @marketId;
DELETE FROM dbo.Payments WHERE PaymentNo = 'PAYTESTCAL1';
INSERT INTO dbo.Payments (PaymentNo, Amount, PaymentType, PaymentMethod, PaymentStatus, PaidTime, CreatedTime)
VALUES ('PAYTESTCAL1', 600, 3, 1, 1, DATEADD(day, -2, @today), DATEADD(day, -2, @today));

INSERT INTO dbo.VendorApplications
    (ApplicationNo, MarketID, VendorID, CategoryID, ProductDescription, NeedElectricity,
     BoothNumber, ReviewStatus, ReviewTime, IsRead, PaymentID, CreatedTime)
SELECT 'APPTESTCAL1', @marketId, @vendorId, @categoryId, N'手作皮革小物與布包（測試資料）', 0,
       'B03', 1, DATEADD(day, -3, @today), 0, PaymentID, DATEADD(day, -5, @today)
FROM dbo.Payments WHERE PaymentNo = 'PAYTESTCAL1';

DELETE FROM dbo.VendorMarketAbsences WHERE MarketID = @marketId;

-- 3. 測試會員追蹤測試攤商，並清掉之前收到的通知
IF NOT EXISTS (SELECT 1 FROM dbo.MemberBrandFollows WHERE MemberID = @memberId AND VendorID = @vendorId)
    INSERT INTO dbo.MemberBrandFollows (MemberID, VendorID, CreatedTime) VALUES (@memberId, @vendorId, GETDATE());

DELETE FROM dbo.Notifications WHERE AccountID = @accountId;

-- 4. 測試攤商帳號：vendor.calendar@marketpie.local／test1234，用來在瀏覽器測「行事曆與公告」頁
--    攤位資料不完整，不會出現在特色品牌
IF NOT EXISTS (SELECT 1 FROM dbo.Accounts WHERE AccountEmail = 'vendor.calendar@marketpie.local')
    INSERT INTO dbo.Accounts (AccountEmail, Password, Status, CreatedTime)
    VALUES ('vendor.calendar@marketpie.local', 'test1234', 0, GETDATE());

DECLARE @vendorAccountId int = (SELECT AccountID FROM dbo.Accounts WHERE AccountEmail = 'vendor.calendar@marketpie.local');
UPDATE dbo.Accounts SET Password = 'test1234', Status = 0 WHERE AccountID = @vendorAccountId;

IF NOT EXISTS (SELECT 1 FROM dbo.Vendors WHERE AccountID = @vendorAccountId)
    INSERT INTO dbo.Vendors (AccountID, RoleID, VendorName, ContactName, ContactPhone, Email, CreatedTime)
    VALUES (@vendorAccountId, 6, N'行事曆測試攤商', N'測試', '0912345678', 'vendor.calendar@marketpie.local', GETDATE());

-- 5. 示範品牌：小山甜點（種子攤商，帳號不能登入）的自填行程與公告，品牌頁 #/brands/{VendorID} 看得到
--    每次執行都重建這個攤商的自填行程與公告；日期都排在週末（這週六、下週日、下下週六）
DECLARE @demoVendorId int = (SELECT VendorID FROM dbo.Vendors WHERE VendorName = N'小山甜點');
IF @demoVendorId IS NOT NULL
BEGIN
    DELETE FROM dbo.VendorEvents WHERE VendorID = @demoVendorId;
    DELETE FROM dbo.VendorAnnouncements WHERE VendorID = @demoVendorId;

    INSERT INTO dbo.VendorEvents
        (VendorID, Title, EventDate, StartTime, EndTime, City, District, Address, Note,
         IsNotified, IsCancelled, CancelReason, CancelledTime, CreatedTime)
    VALUES
        (@demoVendorId, N'信義區週末快閃', CAST(@saturday AS date), '13:00', '18:00',
         N'臺北市', N'信義區', N'松壽路 11 號前廣場', N'這次會帶秋季限定的栗子磅蛋糕', 1, 0, NULL, NULL, GETDATE()),
        (@demoVendorId, N'大稻埕河岸散步', CAST(DATEADD(day, 8, @saturday) AS date), '15:00', '20:00',
         N'臺北市', N'大同區', N'大稻埕碼頭廣場', NULL, 1, 1, N'氣象預報有颱風，這次先休息', GETDATE(), GETDATE()),
        (@demoVendorId, N'板橋社區市集', CAST(DATEADD(day, 14, @saturday) AS date), '10:00', '16:00',
         N'新北市', N'板橋區', N'府中路 15 號', NULL, 1, 0, NULL, NULL, GETDATE());

    INSERT INTO dbo.VendorAnnouncements (VendorID, Title, Content, CreatedTime)
    VALUES
        (@demoVendorId, N'秋季限定開賣', N'栗子磅蛋糕和焙茶費南雪回來了！每場限量 30 份，想預留可以在攤位現場告訴我們。', DATEADD(day, -3, GETDATE())),
        (@demoVendorId, N'十月出攤行程更新', N'十月週末會在信義區和板橋出攤，詳細時間請看下方行事曆。', DATEADD(day, -1, GETDATE()));
END

COMMIT TRANSACTION;

SELECT @accountId AS 測試會員AccountID, @memberId AS MemberID, @marketId AS 測試市集MarketID, @vendorId AS VendorID;
GO
