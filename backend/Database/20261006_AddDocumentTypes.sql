-- 攤商法規文件：一種文件一筆資料
--   DocumentTypes              文件類型清單（要不要填字號、期限，是否為個資）
--   CategoryRequiredDocuments  分類 → 應附文件（IsRequired：1 必附 / 0 選附）
--   VendorDocuments            攤商上傳的文件，改用 DocumentTypeID 對應文件類型
-- 報名時：用報名的分類查 CategoryRequiredDocuments，再比對攤商的 VendorDocuments；
-- 必附文件缺少或已過期（ExpiryDate 早於今天）就不能送出
-- 需先執行 20261006_UpdateCategories.sql；對應表用分類名稱查 ID，各電腦的自動編號不同也沒關係
-- 可重複執行
USE marketpiedb;
GO

-- 篩選索引（UX_VendorDocuments_Vendor_Type）需要這兩個設定；sqlcmd 預設 QUOTED_IDENTIFIER 是 OFF
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

BEGIN TRANSACTION;

-- 1. 「香氛與手工皂」拆成兩類：手工皂、保養品屬於化粧品，香氛蠟燭、擴香不是
UPDATE dbo.Categories
SET CategoryName = N'香氛蠟燭與擴香', Description = N'香氛蠟燭、擴香石、室內噴霧'
WHERE CategoryName = N'香氛與手工皂';

IF NOT EXISTS (SELECT 1 FROM dbo.Categories WHERE CategoryName = N'手工皂與保養品')
    INSERT INTO dbo.Categories (CategoryName, Description, IsActive, CreatedTime, CreatedStaffID, CategoryGroup)
    VALUES (N'手工皂與保養品', N'手工冷製皂、精油、乳霜等保養品（法規上屬於化粧品）', 1, GETDATE(), 1, N'文創手作');

COMMIT TRANSACTION;
GO

-- 2. 文件類型清單
IF OBJECT_ID(N'dbo.DocumentTypes', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.DocumentTypes
    (
        DocumentTypeID int IDENTITY(1,1) NOT NULL,
        DocumentName   nvarchar(50)      NOT NULL,
        Description    nvarchar(200)     NULL,
        NeedNumber     bit               NOT NULL CONSTRAINT DF_DocumentTypes_NeedNumber DEFAULT (0), -- 要填字號／保單號碼
        NeedExpiry     bit               NOT NULL CONSTRAINT DF_DocumentTypes_NeedExpiry DEFAULT (0), -- 要填有效期限
        IsSensitive    bit               NOT NULL CONSTRAINT DF_DocumentTypes_IsSensitive DEFAULT (0), -- 個資，檔案不放公開資料夾
        SortOrder      int               NOT NULL,
        IsActive       bit               NOT NULL CONSTRAINT DF_DocumentTypes_IsActive DEFAULT (1),
        CreatedTime    datetime          NOT NULL CONSTRAINT DF_DocumentTypes_CreatedTime DEFAULT (getdate()),
        CONSTRAINT PK_DocumentTypes PRIMARY KEY (DocumentTypeID),
        CONSTRAINT UQ_DocumentTypes_DocumentName UNIQUE (DocumentName)
    );
END
GO

-- 7～10 是第二階段（依市集要求）才會用到的類型，先建立讓舊資料能對應
SET IDENTITY_INSERT dbo.DocumentTypes ON;

INSERT INTO dbo.DocumentTypes (DocumentTypeID, DocumentName, Description, NeedNumber, NeedExpiry, IsSensitive, SortOrder)
SELECT v.DocumentTypeID, v.DocumentName, v.Description, v.NeedNumber, v.NeedExpiry, v.IsSensitive, v.DocumentTypeID
FROM (VALUES
    (1,  N'食品業者登錄',           N'食品業者登錄字號（食品販售依法必須登錄）',               1, 0, 0),
    (2,  N'健康檢查證明',           N'公立醫院體檢表，通常包含胸部 X 光、A 型肝炎檢查',       0, 1, 1),
    (3,  N'產品責任險投保證明',     N'產品責任保險的保單',                                     1, 1, 0),
    (4,  N'寵物食品申報',           N'寵物食品的申報字號',                                     1, 0, 0),
    (5,  N'化粧品產品登錄',         N'手工皂、保養品等化粧品的產品登錄',                       1, 0, 0),
    (6,  N'有機驗證證書',           N'商品標示「有機」時必須提供',                             1, 1, 0),
    (7,  N'商業登記',               N'公司或商業登記（統一編號）',                             1, 0, 0),
    (8,  N'負責人身分證明',         N'負責人身分證影本',                                       0, 0, 1),
    (9,  N'減免資格證明',           N'身心障礙手冊或原住民身分證明',                           0, 0, 1),
    (10, N'營運事實證明',           N'文化幣等補助活動：實體店面、工作室或體驗活動照片',       0, 0, 0)
) AS v (DocumentTypeID, DocumentName, Description, NeedNumber, NeedExpiry, IsSensitive)
WHERE NOT EXISTS (SELECT 1 FROM dbo.DocumentTypes t WHERE t.DocumentTypeID = v.DocumentTypeID);

SET IDENTITY_INSERT dbo.DocumentTypes OFF;
GO

-- 3. 分類 → 應附文件
IF OBJECT_ID(N'dbo.CategoryRequiredDocuments', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.CategoryRequiredDocuments
    (
        CategoryID     int      NOT NULL,
        DocumentTypeID int      NOT NULL,
        IsRequired     bit      NOT NULL, -- 1 必附（法規強制）／0 選附（市集常要求，第二階段可由市集改為必附）
        CreatedTime    datetime NOT NULL CONSTRAINT DF_CategoryRequiredDocuments_CreatedTime DEFAULT (getdate()),
        CONSTRAINT PK_CategoryRequiredDocuments PRIMARY KEY (CategoryID, DocumentTypeID)
    );
END
GO

INSERT INTO dbo.CategoryRequiredDocuments (CategoryID, DocumentTypeID, IsRequired)
SELECT c.CategoryID, v.DocumentTypeID, v.IsRequired
FROM (VALUES
    -- 美食餐飲：食品登錄必附，體檢、保險選附
    (N'手作甜點與烘焙',       1, 1), (N'手作甜點與烘焙',       2, 0), (N'手作甜點與烘焙',       3, 0),
    (N'咖啡茶飲與軟性飲料',   1, 1), (N'咖啡茶飲與軟性飲料',   2, 0), (N'咖啡茶飲與軟性飲料',   3, 0),
    (N'餐車與行動攤車',       1, 1), (N'餐車與行動攤車',       2, 0), (N'餐車與行動攤車',       3, 0),
    (N'在地特色小吃',         1, 1), (N'在地特色小吃',         2, 0), (N'在地特色小吃',         3, 0),
    -- 小農特產與預先包裝的食品
    (N'生鮮蔬果',             6, 0),
    (N'小農加工品',           1, 1), (N'小農加工品',           3, 0),
    (N'茶葉與咖啡豆',         1, 1), (N'茶葉與咖啡豆',         3, 0),
    (N'包裝食品與伴手禮',     1, 1), (N'包裝食品與伴手禮',     3, 0),
    -- 寵物食品、化粧品
    (N'寵物食品',             4, 1), (N'寵物食品',             3, 0),
    (N'手工皂與保養品',       5, 1)
) AS v (CategoryName, DocumentTypeID, IsRequired)
JOIN dbo.Categories c ON c.CategoryName = v.CategoryName
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.CategoryRequiredDocuments r
    WHERE r.CategoryID = c.CategoryID AND r.DocumentTypeID = v.DocumentTypeID
);
GO

-- 4. 攤商上傳的文件：新增文件類型與字號
IF COL_LENGTH(N'dbo.VendorDocuments', N'DocumentTypeID') IS NULL
    ALTER TABLE dbo.VendorDocuments ADD DocumentTypeID int NULL;
IF COL_LENGTH(N'dbo.VendorDocuments', N'DocumentNo') IS NULL
    ALTER TABLE dbo.VendorDocuments ADD DocumentNo nvarchar(50) NULL;
GO

-- 舊資料用文字的 DocumentType 對應到新的文件類型
UPDATE d
SET DocumentTypeID = v.DocumentTypeID
FROM dbo.VendorDocuments d
JOIN (VALUES
    (N'食品業者登錄', 1),
    (N'寵物食品證明', 4),
    (N'商業登記',     7),
    (N'身分證明',     8)
) AS v (DocumentType, DocumentTypeID) ON v.DocumentType = d.DocumentType
WHERE d.DocumentTypeID IS NULL;
GO

-- 同一個攤商、同一種文件只保留一份（重新上傳就更新原本那筆）
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_VendorDocuments_Vendor_Type' AND object_id = OBJECT_ID(N'dbo.VendorDocuments'))
    CREATE UNIQUE INDEX UX_VendorDocuments_Vendor_Type
        ON dbo.VendorDocuments (VendorID, DocumentTypeID)
        WHERE DocumentTypeID IS NOT NULL;
GO

-- 結果
SELECT c.CategoryGroup, c.CategoryName, t.DocumentName, CASE r.IsRequired WHEN 1 THEN N'必附' ELSE N'選附' END AS Requirement
FROM dbo.CategoryRequiredDocuments r
JOIN dbo.Categories c    ON c.CategoryID = r.CategoryID
JOIN dbo.DocumentTypes t ON t.DocumentTypeID = r.DocumentTypeID
ORDER BY c.CategoryGroup, c.CategoryName, r.IsRequired DESC, t.SortOrder;
SELECT VendorDocumentID, VendorID, DocumentType, DocumentTypeID FROM dbo.VendorDocuments;
GO
