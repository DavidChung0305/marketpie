-- ※ 僅供測試，不要在正式資料庫執行
-- 攤商報名流程的測試市集：已上架且審核通過、報名期間今天起 30 天、攤位 5 攤
-- 招募分類：其他手作設計、寵物用品（非食品）、手作甜點與烘焙、手工皂與保養品
--   攤位分類只有「其他手作設計」「寵物用品」的攤商 → 不用附文件就能報名
--   在「我的攤位」加「手作甜點與烘焙」或「手工皂與保養品」 → 可以測必附文件的流程
-- 需先執行 20261006_UpdateCategories.sql、20261006_AddDocumentTypes.sql；分類用名稱查 ID
-- 可重複執行：每次執行都會把報名期間重設成今天起 30 天，並清掉這場市集的報名，方便重新測試
USE marketpiedb;
GO

SET NOCOUNT ON;
BEGIN TRANSACTION;

DECLARE @marketNo varchar(20) = 'MKTTESTAPPLY';
DECLARE @today datetime = CAST(CAST(GETDATE() AS date) AS datetime);

IF NOT EXISTS (SELECT 1 FROM dbo.Markets WHERE MarketNo = @marketNo)
    INSERT INTO dbo.Markets
        (MarketNo, OrganizerID, MarketName, Description, ContactEmail,
         StartDate, EndDate, ApplicationStartDate, ApplicationEndDate,
         City, District, Address, Status, ReviewStatus, BoothFee, BoothLimit, RecruitmentRequirements)
    VALUES
        (@marketNo, 1, N'報名流程測試市集', N'測試攤商報名流程用的市集', N'test@marketpie.com',
         DATEADD(day, 45, @today), DATEADD(day, 46, @today), @today, DATEADD(day, 30, @today),
         N'臺北市', N'中正區', N'測試路 1 號', 1, 3, 800, 5,
         N'1. 商品需為原創或手作，不收代購商品。' + CHAR(10) +
         N'2. 食品類攤商需具備食品業者登錄字號。' + CHAR(10) +
         N'3. 攤位須自備桌椅與桌布，現場不提供。');

-- 每次執行都重設成可報名的狀態
UPDATE dbo.Markets
SET OrganizerID = 1, Status = 1, ReviewStatus = 3, BoothLimit = 5,
    ApplicationStartDate = @today, ApplicationEndDate = DATEADD(day, 30, @today),
    StartDate = DATEADD(day, 45, @today), EndDate = DATEADD(day, 46, @today)
WHERE MarketNo = @marketNo;

DECLARE @marketId int = (SELECT MarketID FROM dbo.Markets WHERE MarketNo = @marketNo);

-- 招募分類
DELETE FROM dbo.MarketCategories WHERE MarketID = @marketId;
INSERT INTO dbo.MarketCategories (MarketID, CategoryID)
SELECT @marketId, CategoryID
FROM dbo.Categories
WHERE CategoryName IN (N'其他手作設計', N'寵物用品（非食品）', N'手作甜點與烘焙', N'手工皂與保養品');

-- 清掉這場市集的報名
DELETE FROM dbo.VendorApplications WHERE MarketID = @marketId;

COMMIT TRANSACTION;

SELECT MarketID, MarketName, ApplicationStartDate, ApplicationEndDate FROM dbo.Markets WHERE MarketID = @marketId;
GO
