-- 新增攤位照片資料表（前台「我的攤位」至少 3 張攤位照片）
-- 結構比照 MarketImages：圖片檔案存在 wwwroot/uploads，資料表只存路徑
USE marketpiedb;
GO

IF OBJECT_ID(N'dbo.VendorImages', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.VendorImages
    (
        VendorImageID int IDENTITY(1,1) NOT NULL,
        VendorID      int               NOT NULL,
        ImageUrl      nvarchar(500)     NOT NULL,
        SortOrder     int               NOT NULL,
        CreatedTime   datetime          NOT NULL CONSTRAINT DF_VendorImages_CreatedTime DEFAULT (getdate()),
        CONSTRAINT PK_VendorImages PRIMARY KEY (VendorImageID)
    );

    CREATE INDEX IX_VendorImages_VendorID ON dbo.VendorImages (VendorID);
END
GO
