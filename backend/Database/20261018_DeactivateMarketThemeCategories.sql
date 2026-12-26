-- 停用初始資料裡的「市集主題」分類（親子市集、音樂市集……）
-- Categories 同時是主辦方招募類別與攤商分類，這些主題混在裡面會讓攤商報名時配不到招募類別，
-- 也沒有對應的應附文件，所以只停用、不刪除（保留 ID，避免既有關聯資料失效）
-- 用名稱比對，各自電腦的 CategoryID 不同也能用；可重複執行
-- 「夜市型市集」「寵物市集」先保留，確認後再加進下面的清單
USE marketpiedb;
GO

BEGIN TRANSACTION;

DECLARE @themes TABLE (CategoryName nvarchar(60));
INSERT INTO @themes VALUES
 (N'親子市集'),
 (N'音樂市集'),
 (N'藝術市集'),
 (N'職人市集'),
 (N'校園市集'),
 (N'在地特色市集'),
 (N'健康永續市集'),
 (N'戶外露營市集');

-- 停用前先列出仍被引用的筆數，有資料的話要另外處理
SELECT c.CategoryID, c.CategoryName,
       (SELECT COUNT(*) FROM dbo.MarketCategories mc WHERE mc.CategoryID = c.CategoryID) AS MarketCategories,
       (SELECT COUNT(*) FROM dbo.VendorCategories vc WHERE vc.CategoryID = c.CategoryID) AS VendorCategories,
       (SELECT COUNT(*) FROM dbo.VendorApplications va WHERE va.CategoryID = c.CategoryID) AS VendorApplications
FROM dbo.Categories c
WHERE c.CategoryName IN (SELECT CategoryName FROM @themes);

UPDATE dbo.Categories SET IsActive = 0
WHERE CategoryName IN (SELECT CategoryName FROM @themes) AND IsActive = 1;

COMMIT TRANSACTION;
GO

SELECT CategoryID, CategoryGroup, CategoryName, IsActive FROM dbo.Categories ORDER BY IsActive, CategoryGroup, CategoryID;
GO
