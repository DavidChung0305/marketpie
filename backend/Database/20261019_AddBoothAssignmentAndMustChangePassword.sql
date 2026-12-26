-- 補上 2026-10-19 合併 dev 進來、但 dev 沒有附腳本的欄位
--   Markets.BoothAssignmentStartedAt／BoothAssignmentPublishedAt：主辦方攤位安排的開始與正式公布時間（f2）
--   Accounts.MustChangePassword：BCrypt 密碼雜湊（f1）
-- 沒跑的話，讀市集的 API 會出現「無效的資料行名稱 BoothAssignmentStartedAt」
-- 可重複執行
USE marketpiedb;
GO

IF COL_LENGTH(N'dbo.Markets', N'BoothAssignmentStartedAt') IS NULL
    ALTER TABLE dbo.Markets ADD BoothAssignmentStartedAt datetime2 NULL;
GO

IF COL_LENGTH(N'dbo.Markets', N'BoothAssignmentPublishedAt') IS NULL
    ALTER TABLE dbo.Markets ADD BoothAssignmentPublishedAt datetime2 NULL;
GO

IF COL_LENGTH(N'dbo.Accounts', N'MustChangePassword') IS NULL
    ALTER TABLE dbo.Accounts ADD MustChangePassword bit NOT NULL
        CONSTRAINT DF_Accounts_MustChangePassword DEFAULT (0);
GO
