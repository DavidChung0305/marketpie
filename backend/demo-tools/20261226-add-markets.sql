-- 新增 3 個可報名的展示市集（主辦方 organizer01 = OrganizerID 8），攤位從 1042 複製
SET XACT_ABORT ON;
SET NOCOUNT ON;
BEGIN TRAN;

IF EXISTS (SELECT 1 FROM Markets WHERE MarketNo IN ('MKT00000091','MKT00000092','MKT00000093'))
    THROW 50001, N'MarketNo 已存在，可能已經執行過', 1;
IF (SELECT COUNT(*) FROM MarketBooths WHERE MarketID = 1042) < 24
    THROW 50002, N'範本 1042 的攤位不足 24 個', 1;

DECLARE @m TABLE (
    No varchar(20), Name nvarchar(100), Descr nvarchar(500), Poster nvarchar(300),
    S date, E date, AS_ date, AE date, City nvarchar(20), Dist nvarchar(20), Addr nvarchar(200),
    Fee decimal(10,0), Lim int, Req nvarchar(1000), Cats varchar(100));

INSERT INTO @m VALUES
('MKT00000091', N'信義午後咖啡市集',
 N'在信義區的午後，集合自家烘焙咖啡、手作甜點與在地伴手禮。邊散步邊試喝，找到你喜歡的那一杯。',
 '/uploads/organizers/8/06a8ad089cc24edeb066e7afe8f8ae8b.png',
 '2027-03-20','2027-03-21','2026-12-26','2027-03-12', N'臺北市', N'信義區', N'信義商圈戶外廣場',
 800, 20,
 N'限本場招募類別；咖啡與茶飲攤商請標示豆種或茶葉產地。
餐飲攤商請依報名分類提供有效文件，現場標示成分及過敏原。
每攤 3 × 3 公尺，提供一桌二椅；用電需求請事先申報，禁止明火。
活動開始前一小時進場，結束後一小時內撤場；自行分類帶走垃圾。
攤位費為整場兩日費用。遇天候因素由主辦方通知調整。',
 '1,2,19,27'),
('MKT00000092', N'板橋河濱手作市集',
 N'春天的河濱，聚集飾品、插畫、器皿與布藝創作者，還有現場 DIY 體驗，帶一件親手做的小物回家。',
 '/uploads/organizers/8/2417268d3e43460e9e28096112673f39.png',
 '2027-04-03','2027-04-04','2026-12-26','2027-03-26', N'新北市', N'板橋區', N'板橋河濱公園活動草地',
 600, 16,
 N'限本場招募類別；商品需為原創或手作，請於報名時附上作品照片。
DIY 體驗攤位請註明每場人數與所需時間。
每攤 3 × 3 公尺，提供一桌二椅；如需用電請事先申報。
活動開始前一小時進場，結束後一小時內撤場；自行分類帶走垃圾。
攤位費為整場兩日費用。遇天候因素由主辦方通知調整。',
 '3,9,10,13,14,25'),
('MKT00000093', N'港邊生活選物市集',
 N'在鹽埕的港邊倉庫旁，挑選香氛、手工皂、植栽與生活雜貨，再配一杯咖啡和小點心，度過悠閒的週末。',
 '/uploads/organizers/8/ed6f53ce20a447c69ff4fed2dfc71bba.png',
 '2027-04-17','2027-04-18','2026-12-26','2027-04-09', N'高雄市', N'鹽埕區', N'港邊倉庫前廣場',
 700, 24,
 N'限本場招募類別；香氛與保養品攤商請提供成分標示。
餐飲攤商請依報名分類提供有效文件，現場標示成分及過敏原。
每攤 3 × 3 公尺，提供一桌二椅；用電需求請事先申報，禁止明火。
活動開始前一小時進場，結束後一小時內撤場；自行分類帶走垃圾。
攤位費為整場兩日費用。遇天候因素由主辦方通知調整。',
 '1,2,4,11,12,23');

DECLARE @no varchar(20), @newId int;
DECLARE cur CURSOR LOCAL FAST_FORWARD FOR SELECT No FROM @m ORDER BY No;
OPEN cur;
FETCH NEXT FROM cur INTO @no;
WHILE @@FETCH_STATUS = 0
BEGIN
    INSERT INTO Markets (MarketNo, OrganizerID, MarketName, Description, PosterUrl, ContactEmail,
        StartDate, EndDate, ApplicationStartDate, ApplicationEndDate, City, District, Address,
        Status, ReviewStatus, ReviewedTime, BoothFee, BoothLimit, RecruitmentRequirements,
        BoothWidth, BoothDepth, SubmittedTime, CreatedTime)
    SELECT No, 8, Name, Descr, Poster, 'organizer8@example.com',
        S, E, AS_, AE, City, Dist, Addr,
        1, 3, '2026-12-26 10:00', Fee, Lim, Req,
        3, 3, '2026-12-26 09:00', '2026-12-26 09:00'
    FROM @m WHERE No = @no;
    SET @newId = SCOPE_IDENTITY();

    INSERT INTO MarketCategories (MarketID, CategoryID)
    SELECT @newId, CAST(value AS int) FROM @m CROSS APPLY STRING_SPLIT(Cats, ',') WHERE No = @no;

    INSERT INTO MarketBooths (MarketID, BoothNumber)
    SELECT TOP ((SELECT Lim FROM @m WHERE No = @no)) @newId, BoothNumber
    FROM MarketBooths WHERE MarketID = 1042 ORDER BY BoothNumber;

    INSERT INTO MarketImages (MarketID, ImageUrl, SortOrder, CreatedTime)
    SELECT @newId, Poster, 1, '2026-12-26 09:00' FROM @m WHERE No = @no;

    INSERT INTO MarketSchedules (MarketID, ScheduleDate, StartTime, EndTime)
    SELECT @newId, S, '11:00', '18:00' FROM @m WHERE No = @no
    UNION ALL
    SELECT @newId, E, '11:00', '18:00' FROM @m WHERE No = @no;

    FETCH NEXT FROM cur INTO @no;
END
CLOSE cur; DEALLOCATE cur;

-- 驗收：攤位數要等於 BoothLimit，每個市集 1 張圖、2 個場次
SELECT m.MarketID, m.MarketNo, m.MarketName, m.BoothLimit,
    (SELECT COUNT(*) FROM MarketBooths b WHERE b.MarketID = m.MarketID) AS booths,
    (SELECT COUNT(*) FROM MarketCategories c WHERE c.MarketID = m.MarketID) AS cats,
    (SELECT COUNT(*) FROM MarketImages i WHERE i.MarketID = m.MarketID) AS imgs,
    (SELECT COUNT(*) FROM MarketSchedules s WHERE s.MarketID = m.MarketID) AS sched
FROM Markets m WHERE m.MarketNo IN ('MKT00000091','MKT00000092','MKT00000093');

IF EXISTS (SELECT 1 FROM Markets m WHERE m.MarketNo IN ('MKT00000091','MKT00000092','MKT00000093')
    AND ((SELECT COUNT(*) FROM MarketBooths b WHERE b.MarketID = m.MarketID) <> m.BoothLimit
      OR (SELECT COUNT(*) FROM MarketSchedules s WHERE s.MarketID = m.MarketID) <> 2
      OR (SELECT COUNT(*) FROM MarketImages i WHERE i.MarketID = m.MarketID) <> 1))
    THROW 50003, N'驗收失敗，整個取消', 1;

COMMIT;
SELECT @@TRANCOUNT AS open_tran;
