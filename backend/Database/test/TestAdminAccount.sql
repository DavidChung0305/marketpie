-- ※ 僅供測試，不要在正式資料庫執行
-- 建立後台最高管理者測試帳號：admin@marketpie.com ／ Admin@1234
-- 密碼是 Admin@1234 的 BCrypt 雜湊；不強制首次登入改密碼，方便測試
-- 可重複執行：帳號已存在時會把密碼、狀態重設回來，並確保有最高管理者（RoleID 1）的員工資料
USE marketpiedb;
GO

SET NOCOUNT ON;
BEGIN TRANSACTION;

DECLARE @email varchar(100) = 'admin@marketpie.com';
DECLARE @hash varchar(60) = '$2a$11$dsLo/MNaB9o1qXoTN1b1cOMf1Ldzor/EpsCYE.OzHy2te/ghuqKY6';

IF NOT EXISTS (SELECT 1 FROM dbo.Accounts WHERE AccountEmail = @email)
    INSERT INTO dbo.Accounts (AccountEmail, Password, Status, MustChangePassword)
    VALUES (@email, @hash, 0, 0);
ELSE
    UPDATE dbo.Accounts
    SET Password = @hash, Status = 0, MustChangePassword = 0
    WHERE AccountEmail = @email;

DECLARE @accountId int = (SELECT AccountID FROM dbo.Accounts WHERE AccountEmail = @email);

IF NOT EXISTS (SELECT 1 FROM dbo.Staffs WHERE AccountID = @accountId)
    INSERT INTO dbo.Staffs (AccountID, RoleID, StaffName, Phone, Birth)
    VALUES (@accountId, 1, N'測試管理者', '0900000000', '1990-01-01');
ELSE
    UPDATE dbo.Staffs SET RoleID = 1 WHERE AccountID = @accountId;

COMMIT TRANSACTION;

SELECT a.AccountID, a.AccountEmail, s.StaffID, s.RoleID
FROM dbo.Accounts a
JOIN dbo.Staffs s ON s.AccountID = a.AccountID
WHERE a.AccountEmail = @email;
