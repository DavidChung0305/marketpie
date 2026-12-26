using Microsoft.EntityFrameworkCore;
using prjMarketPie.Models;

namespace prjMarketPie.Services.Development
{
    public class CDevPasswordResetService
    {
        private readonly MarketpiedbContext _context;
        private readonly CPasswordService _pService;
        private readonly IWebHostEnvironment _env;
        public CDevPasswordResetService(MarketpiedbContext context, CPasswordService pService, IWebHostEnvironment env)
        {
            _context = context;
            _pService = pService;
            _env = env;
        }
        // 一鍵更新成雜湊密碼(此方法僅限本機開發測試用)
        public async Task<int> ResetAllPasswordsAsync()
        {
            // 確認開發環境
            if (!_env.IsDevelopment())
            {
                throw new InvalidOperationException("此功能僅限開發環境使用");
            }
            // 確認資料庫連線(必須是連接本機 SQL Server 的 marketpiedb 測試資料庫)
            var connection = _context.Database.GetDbConnection();
            string server = connection.DataSource;
            string database = connection.Database;
            bool isLocalServer =
                server == "." ||
                server.Equals("(local)", StringComparison.OrdinalIgnoreCase) ||
                server.Equals("localhost", StringComparison.OrdinalIgnoreCase) ||
                server.Equals(
                    @"(localdb)\MSSQLLocalDB",
                    StringComparison.OrdinalIgnoreCase);
            bool isTestDatabase =
                database.Equals(
                    "marketpiedb",
                    StringComparison.OrdinalIgnoreCase);
            if (!isLocalServer || !isTestDatabase)
            {
                throw new InvalidOperationException(
                    "僅允許重設本機 marketpiedb 測試資料庫");
            }
            // 取得所有測試用的帳號
            var accounts = await _context.Accounts.ToListAsync();
            // 統一重設成明文密碼 test1234 的 BCrypt 雜湊
            foreach (var a in accounts)
            {
                a.Password = _pService.HashPassword("test1234");
            }
            await _context.SaveChangesAsync();
            return accounts.Count;
        }
    }
}
