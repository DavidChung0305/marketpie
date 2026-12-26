namespace prjMarketPie.Services
{
    public class CPasswordService
    {
        // 將明文密碼轉成 BCrypt 雜湊
        public string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password);
        }
        // 驗證輸入的密碼是否正確
        public bool VerifyPassword(string password, string passwordHash)
        {
            return BCrypt.Net.BCrypt.Verify(password, passwordHash);
        }
    }
}
