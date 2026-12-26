-- 攤商分類擴充：6 個 → 25 個，並新增「群組」欄位讓畫面可以分區顯示
-- 分類依「需要的法規文件是否相同」切分，之後的「分類 → 應附文件」對應表會用到
-- Categories 同時給主辦方招募類別（MarketCategories）、攤位分類（VendorCategories）、報名（VendorApplications）使用，
-- 所以既有的 ID 1～6 只改名稱與說明，不刪除、不重新編號
-- 可重複執行：欄位已存在就不新增，分類名稱已存在就不重複新增
USE marketpiedb;
GO

IF COL_LENGTH(N'dbo.Categories', N'CategoryGroup') IS NULL
    ALTER TABLE dbo.Categories ADD CategoryGroup nvarchar(20) NULL;
GO

BEGIN TRANSACTION;

-- 既有分類：改名、補群組
UPDATE dbo.Categories SET CategoryName = N'手作甜點與烘焙',       CategoryGroup = N'美食餐飲', Description = N'塔類、馬卡龍、手工餅乾、巴斯克乳酪蛋糕、雞蛋糕等甜點與烘焙食品' WHERE CategoryID = 1;
UPDATE dbo.Categories SET CategoryName = N'咖啡茶飲與軟性飲料',   CategoryGroup = N'美食餐飲', Description = N'手沖咖啡、特調氣泡飲、鮮奶茶、康普茶等飲品（不含酒類）' WHERE CategoryID = 2;
UPDATE dbo.Categories SET CategoryName = N'其他手作設計',         CategoryGroup = N'文創手作', Description = N'不屬於其他文創分類的手工藝與設計商品' WHERE CategoryID = 3;
UPDATE dbo.Categories SET                                          CategoryGroup = N'其他'                                                                   WHERE CategoryID = 4;
UPDATE dbo.Categories SET CategoryName = N'寵物用品（非食品）',   CategoryGroup = N'其他',     Description = N'寵物玩具、服飾、生活用品（寵物食品請選「寵物食品」）' WHERE CategoryID = 5;
UPDATE dbo.Categories SET CategoryName = N'服飾配件（非手作）',   CategoryGroup = N'其他',     Description = N'服飾、飾品與配件（手作飾品請選「手作飾品與配件」）' WHERE CategoryID = 6;
UPDATE dbo.Categories SET                                          CategoryGroup = N'其他'                                                                   WHERE CategoryID = 7;

-- 新增分類
DECLARE @new TABLE (CategoryName nvarchar(60), CategoryGroup nvarchar(20), Description nvarchar(500), SortKey int);
INSERT INTO @new VALUES
 (N'手作飾品與配件',       N'文創手作', N'金工銀飾、天然石、永生花飾品、手工編織包、髮飾、陶製耳環', 1),
 (N'原創插畫與印刷周邊',   N'文創手作', N'插畫明信片、紙膠帶、貼紙、帆布袋、徽章、似顏繪', 2),
 (N'香氛蠟燭與擴香',       N'文創手作', N'香氛蠟燭、擴香石、室內噴霧', 3),
 (N'手工皂與保養品',       N'文創手作', N'手工冷製皂、精油、乳霜等保養品（法規上屬於化粧品）', 3),
 (N'工藝與生活器皿',       N'文創手作', N'手作陶器、木雕餐具、玻璃工藝品、微縮模型', 4),
 (N'皮革與布藝手作',       N'文創手作', N'手工皮件、刺繡布包、拼布衣物、寵物服飾配件', 5),
 (N'餐車與行動攤車',       N'美食餐飲', N'漢堡、三明治、現烤披薩、刨冰等餐車與行動攤車', 6),
 (N'在地特色小吃',         N'美食餐飲', N'炸物、章魚燒、滷味、油飯、鹽水雞等現場製作小吃', 7),
 (N'生鮮蔬果',             N'小農特產', N'小農直送的季節蔬菜、鮮果、菇類', 8),
 (N'小農加工品',           N'小農特產', N'柴燒黑糖、蜜餞、果醬、蜂蜜、水果醋', 9),
 (N'茶葉與咖啡豆',         N'小農特產', N'自產茶葉、在地烘焙咖啡豆', 10),
 (N'古著與二手衣物',       N'古董二手', N'古著、工裝、二手品牌衣物、古董包款、皮鞋', 11),
 (N'古玩與懷舊雜貨',       N'古董二手', N'黑膠唱片、復古玩具、舊書老報紙、台灣早期生活道具', 12),
 (N'西洋古董與底片相機',   N'古董二手', N'歐洲跳蚤市場選物、底片相機、古典時鐘', 13),
 (N'植栽與綠意',           N'體驗服務', N'塊根植物、多肉、空氣鳳梨、觀葉植物、苔球', 14),
 (N'身心靈與占卜',         N'體驗服務', N'塔羅牌、人類圖、占星', 15),
 (N'現場 DIY 體驗教學',    N'體驗服務', N'串珠、流體熊、苔球等現場手作體驗', 16),
 (N'寵物食品',             N'其他',     N'寵物零食、鮮食、凍乾等寵物食品', 17),
 (N'包裝食品與伴手禮',     N'其他',     N'醬料、果乾、餅乾禮盒等預先包裝的食品', 18);

INSERT INTO dbo.Categories (CategoryName, Description, IsActive, CreatedTime, CreatedStaffID, CategoryGroup)
SELECT n.CategoryName, n.Description, 1, GETDATE(), 1, n.CategoryGroup
FROM @new n
WHERE NOT EXISTS (SELECT 1 FROM dbo.Categories c WHERE c.CategoryName = n.CategoryName)
ORDER BY n.SortKey;

COMMIT TRANSACTION;
GO

SELECT CategoryID, CategoryGroup, CategoryName, IsActive FROM dbo.Categories ORDER BY CategoryGroup, CategoryID;
GO
