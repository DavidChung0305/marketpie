-- 公告通知收回：Notifications 記下是哪一則品牌公告（NotificationType 6）
--   攤商刪除公告時，連同已送給追蹤者的通知（已讀、未讀都算）一起刪除
--   加欄位之前發出的公告通知，用「同一攤商、內容相同、發送時間和公告建立時間相差 1 分鐘內」補上對應；
--   公告在這之前就被刪掉的通知對不到，維持原樣
-- 可重複執行
USE marketpiedb;
GO

IF COL_LENGTH(N'dbo.Notifications', N'VendorAnnouncementID') IS NULL
    ALTER TABLE dbo.Notifications ADD VendorAnnouncementID int NULL;
GO

-- 專案的資料表不使用外鍵，刪除公告時由程式先刪通知（VendorCalendarService.DeleteAnnouncementAsync）
-- 舊版腳本曾經建立外鍵，跑過的資料庫在這裡移除
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Notifications_VendorAnnouncements')
    ALTER TABLE dbo.Notifications DROP CONSTRAINT FK_Notifications_VendorAnnouncements;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes
               WHERE name = N'IX_Notifications_VendorAnnouncementID' AND object_id = OBJECT_ID(N'dbo.Notifications'))
    CREATE INDEX IX_Notifications_VendorAnnouncementID ON dbo.Notifications (VendorAnnouncementID);
GO

-- 補上舊通知；同一攤商同樣內容在 1 分鐘內發了兩則時，取時間最接近的那一則
UPDATE n
SET n.VendorAnnouncementID = a.VendorAnnouncementID
FROM dbo.Notifications n
CROSS APPLY (
    SELECT TOP 1 va.VendorAnnouncementID
    FROM dbo.VendorAnnouncements va
    WHERE va.VendorID = n.VendorID
      AND va.Content = n.Content
      AND ABS(DATEDIFF(SECOND, va.CreatedTime, n.SendTime)) <= 60
    ORDER BY ABS(DATEDIFF(MILLISECOND, va.CreatedTime, n.SendTime))
) a
WHERE n.NotificationType = 6
  AND n.VendorID IS NOT NULL
  AND n.VendorAnnouncementID IS NULL;
GO
