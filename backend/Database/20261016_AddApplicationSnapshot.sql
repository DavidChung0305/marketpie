-- 報名快照：送出報名當下的攤位資料、商品、照片與文件（JSON）
--   主辦方審核以快照為準，攤商之後修改攤位資料或文件不會影響已送出的報名
--   文件檔案在送出時另外複製一份（App_Data/vendor-documents/{vendorId}/），攤商更新文件刪掉舊檔也不受影響
--   舊的報名沒有快照，網站啟動時會用當下的資料自動補建（ApplicationSnapshotService.BackfillAsync）
-- 可重複執行
USE marketpiedb;
GO

IF COL_LENGTH(N'dbo.VendorApplications', N'SubmittedSnapshot') IS NULL
    ALTER TABLE dbo.VendorApplications ADD SubmittedSnapshot nvarchar(max) NULL;
GO
