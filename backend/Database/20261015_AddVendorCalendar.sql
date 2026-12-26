-- 攤商行事曆、公告與會員通知
--   MemberBrandFollows     會員追蹤品牌（公告、新行程、臨時不出攤都通知追蹤者）
--   MemberMarketFavorites  會員收藏市集；收藏功能還沒做，先建表。臨時不出攤會通知收藏該場的會員
--   VendorEvents           攤商自填的平台外出攤行程；IsCancelled = 1 是臨時不出攤
--   VendorMarketAbsences   平台市集（報名通過且已付款）的臨時不出攤；不改報名與付款資料
--   VendorAnnouncements    攤商公告
--   Notifications          新增 VendorID，通知連到品牌頁
-- Notifications.NotificationType：1～4 是既有的種子資料（市集審核、報名審核、付款提醒、活動提醒），
--   5 品牌新行程、6 品牌公告、7 臨時不出攤
-- 和現有資料表一樣不建外鍵；可重複執行
USE marketpiedb;
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

-- 1. 會員追蹤品牌
IF OBJECT_ID(N'dbo.MemberBrandFollows', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.MemberBrandFollows
    (
        MemberID    int      NOT NULL,
        VendorID    int      NOT NULL,
        CreatedTime datetime NOT NULL CONSTRAINT DF_MemberBrandFollows_CreatedTime DEFAULT (getdate()),
        CONSTRAINT PK_MemberBrandFollows PRIMARY KEY (MemberID, VendorID)
    );
    -- 發通知時用品牌找追蹤者
    CREATE INDEX IX_MemberBrandFollows_VendorID ON dbo.MemberBrandFollows (VendorID);
END
GO

-- 2. 會員收藏市集（功能之後做）
IF OBJECT_ID(N'dbo.MemberMarketFavorites', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.MemberMarketFavorites
    (
        MemberID    int      NOT NULL,
        MarketID    int      NOT NULL,
        CreatedTime datetime NOT NULL CONSTRAINT DF_MemberMarketFavorites_CreatedTime DEFAULT (getdate()),
        CONSTRAINT PK_MemberMarketFavorites PRIMARY KEY (MemberID, MarketID)
    );
    CREATE INDEX IX_MemberMarketFavorites_MarketID ON dbo.MemberMarketFavorites (MarketID);
END
GO

-- 3. 攤商自填行程
IF OBJECT_ID(N'dbo.VendorEvents', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.VendorEvents
    (
        VendorEventID int IDENTITY(1,1) NOT NULL,
        VendorID      int               NOT NULL,
        Title         nvarchar(50)      NOT NULL, -- 例如「信義區週末快閃」
        EventDate     date              NOT NULL,
        StartTime     time(0)           NOT NULL,
        EndTime       time(0)           NOT NULL,
        City          nvarchar(10)      NOT NULL,
        District      nvarchar(10)      NULL,
        Address       nvarchar(100)     NULL,     -- 不含縣市與區
        Note          nvarchar(200)     NULL,
        IsNotified    bit               NOT NULL CONSTRAINT DF_VendorEvents_IsNotified DEFAULT (0), -- 已通知追蹤者就不能刪，只能改成臨時不出攤
        IsCancelled   bit               NOT NULL CONSTRAINT DF_VendorEvents_IsCancelled DEFAULT (0),
        CancelReason  nvarchar(100)     NULL,
        CancelledTime datetime          NULL,
        CreatedTime   datetime          NOT NULL CONSTRAINT DF_VendorEvents_CreatedTime DEFAULT (getdate()),
        UpdatedTime   datetime          NULL,
        CONSTRAINT PK_VendorEvents PRIMARY KEY (VendorEventID)
    );
    CREATE INDEX IX_VendorEvents_VendorID_EventDate ON dbo.VendorEvents (VendorID, EventDate);
END
GO

-- 4. 平台市集的臨時不出攤：一場市集一筆（多天的市集整場都不出攤）
IF OBJECT_ID(N'dbo.VendorMarketAbsences', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.VendorMarketAbsences
    (
        VendorID    int           NOT NULL,
        MarketID    int           NOT NULL,
        Reason      nvarchar(100) NOT NULL,
        CreatedTime datetime      NOT NULL CONSTRAINT DF_VendorMarketAbsences_CreatedTime DEFAULT (getdate()),
        CONSTRAINT PK_VendorMarketAbsences PRIMARY KEY (VendorID, MarketID)
    );
    CREATE INDEX IX_VendorMarketAbsences_MarketID ON dbo.VendorMarketAbsences (MarketID);
END
GO

-- 5. 攤商公告
IF OBJECT_ID(N'dbo.VendorAnnouncements', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.VendorAnnouncements
    (
        VendorAnnouncementID int IDENTITY(1,1) NOT NULL,
        VendorID             int               NOT NULL,
        Title                nvarchar(50)      NOT NULL,
        Content              nvarchar(500)     NOT NULL,
        CreatedTime          datetime          NOT NULL CONSTRAINT DF_VendorAnnouncements_CreatedTime DEFAULT (getdate()),
        CONSTRAINT PK_VendorAnnouncements PRIMARY KEY (VendorAnnouncementID)
    );
    CREATE INDEX IX_VendorAnnouncements_VendorID ON dbo.VendorAnnouncements (VendorID, CreatedTime DESC);
END
GO

-- 6. 通知連到品牌
IF COL_LENGTH('dbo.Notifications', 'VendorID') IS NULL
    ALTER TABLE dbo.Notifications ADD VendorID int NULL;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Notifications_AccountID' AND object_id = OBJECT_ID(N'dbo.Notifications'))
    CREATE INDEX IX_Notifications_AccountID ON dbo.Notifications (AccountID, IsRead);
GO
