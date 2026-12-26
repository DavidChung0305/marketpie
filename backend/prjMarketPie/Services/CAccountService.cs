using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using prjMarketPie.DTO;
using prjMarketPie.Models;
using System.Security.Cryptography;
using System.Text;

namespace prjMarketPie.Services
{
    public class CAccountService
    {   // 此 Service 用來處理：帳號、登入規則、註冊、使用者基本資料
        private readonly MarketpiedbContext _context;
        private readonly CPasswordService _pService;
        private readonly CEmailService _emailService;
        private readonly CRateLimitService _rlService;
        private readonly IConfiguration _config;
        public CAccountService(
            MarketpiedbContext context,
            CPasswordService pService,
            CEmailService emailService,
            CRateLimitService rlService,
            IConfiguration config)
        {
            _context = context;
            _pService = pService;
            _emailService = emailService;
            _rlService = rlService;
            _config = config;
       }
        // 平台方身分群組
        public bool IsAdminRole(int roleId)
        {
            CEnums.Role role = (CEnums.Role)roleId;
            return role == CEnums.Role.最高管理者 ||
                   role == CEnums.Role.管理者 ||
                   role == CEnums.Role.客服 ||
                   role == CEnums.Role.一般員工;
        }
        // 使用者身分群組
        public bool IsUserRole(int roleId)
        {
            CEnums.Role role = (CEnums.Role)roleId;
            return role == CEnums.Role.主辦方 ||
                   role == CEnums.Role.攤商 ||
                   role == CEnums.Role.一般會員;
        }
        // 判斷登入者是屬於前端還是後端
        public bool CanLogin(int roleId, CEnums.LoginType loginType)
        {
            if (loginType == CEnums.LoginType.Admin)
                return IsAdminRole(roleId);
            return IsUserRole(roleId);
        }
        // 根據 AccountId 及登入入口取得帳號身分
        private async Task<int?> GetAccountRoleIdAsync(int accountId, CEnums.LoginType loginType)
        {
            if (loginType == CEnums.LoginType.Admin)
            {
                return await _context.Staffs
                    .Where(s => s.AccountId == accountId)
                    .Select(s => (int?)s.RoleId)
                    .FirstOrDefaultAsync();
            }
            if (loginType == CEnums.LoginType.User)
            {
                int? roleId = await _context.Organizers
                    .Where(o => o.AccountId == accountId)
                    .Select(o => (int?)o.RoleId)
                    .FirstOrDefaultAsync();
                if (!roleId.HasValue)
                {
                    roleId = await _context.Vendors
                        .Where(v => v.AccountId == accountId)
                        .Select(v => (int?)v.RoleId)
                        .FirstOrDefaultAsync();
                }
                if (!roleId.HasValue)
                {
                    roleId = await _context.Members
                        .Where(m => m.AccountId == accountId)
                        .Select(m => (int?)m.RoleId)
                        .FirstOrDefaultAsync();
                }
                return roleId;
            }
            return null;
        }
        // 用 Email 取得帳號
        public Account? GetAccountByEmail(string email)
        {
            return _context.Accounts.FirstOrDefault(a => a.AccountEmail == email);
        }
        // 把 AccountStatus 轉成對應的 StatusName
        public string GetStatusName(int status)
        {
            CEnums.AccountStatus accountStatus = (CEnums.AccountStatus)status;
            return accountStatus.ToString();
        }
        // 修改密碼
        public async Task<string> ChangePasswordAsync(int accountId, CChangePasswordDTO dto)
        {
            // 取得目前登入的帳號
            Account? account = await _context.Accounts.FirstOrDefaultAsync(a => a.AccountId == accountId);
            if (account == null)
                return "找不到帳號資料";
            if (account.Status != (int)CEnums.AccountStatus.正常)
            {
                return "此帳號目前無法修改密碼，若有疑問請聯繫客服";
            }
            // 檢查目前的密碼
            if (!_pService.VerifyPassword(dto.OldPassword, account.Password))
                return "目前密碼不正確";
            // 檢查新舊密碼是否相同
            if (_pService.VerifyPassword(dto.NewPassword, account.Password))
                return "新密碼不可與目前密碼相同";
            // 將新密碼轉成 BCrypt 雜湊
            account.Password = _pService.HashPassword(dto.NewPassword);
            // 若 MustChangePassword 原本為 true，修改成功後轉為 false
            account.MustChangePassword = false;
            await _context.SaveChangesAsync();
            return "";
        }

        // 忘記密碼(會產生重設密碼用的 Token )
        public async Task ForgotPasswordAsync(CForgotPasswordDTO dto, CEnums.LoginType loginType)
        {
            string email = dto.AccountEmail.Trim();

            Account? account = await _context.Accounts
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.AccountEmail == email);

            // 不存在、停權、停用的帳號不寄信
            if (account == null ||
                account.Status == (int)CEnums.AccountStatus.停權 ||
                account.Status == (int)CEnums.AccountStatus.停用)
            {
                return;
            }

            // 確認帳號身分是否符合登入入口
            int? roleId = await GetAccountRoleIdAsync(account.AccountId, loginType);

            if (!roleId.HasValue || !CanLogin(roleId.Value, loginType))
            {
                return;
            }

            // 取得重設密碼網址
            string configKey = loginType == CEnums.LoginType.Admin
                ? "AdminSettings:BaseUrl"
                : "FrontendSettings:BaseUrl";

            string baseUrl = _config[configKey]
                ?? throw new InvalidOperationException("尚未設定重設密碼網址");

            string resetPath = loginType == CEnums.LoginType.Admin
                ? "/Account/ResetPassword"
                : "/#/reset-password";

            string mail = account.AccountEmail.Trim().ToLowerInvariant();
            string key = "ForgotPassword:" + mail;

            // 先檢查寄信限制，通過後才開始資料庫交易
            await _rlService.ExecuteAsync(
                key,
                5,
                TimeSpan.FromHours(1),
                TimeSpan.FromSeconds(60),
                async () =>
                {
                    await using var transaction = await _context.Database
                        .BeginTransactionAsync(System.Data.IsolationLevel.Serializable);

                    try
                    {
                        // 鎖定帳號，避免同時申請重設密碼
                        Account? lockedAccount = await _context.Accounts
                            .FromSqlInterpolated($@"
                                SELECT * FROM Accounts WITH (UPDLOCK, HOLDLOCK)
                                WHERE AccountId = {account.AccountId}")
                            .FirstOrDefaultAsync();

                        // 再次確認帳號狀態，避免檢查後帳號狀態被修改
                        if (lockedAccount == null ||
                            lockedAccount.Status == (int)CEnums.AccountStatus.停權 ||
                            lockedAccount.Status == (int)CEnums.AccountStatus.停用)
                        {
                            await transaction.RollbackAsync();
                            return false;
                        }

                        // 產生安全隨機 Token
                        string token = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));

                        // 儲存 SHA-256 雜湊，不儲存原始 Token
                        string tokenHash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));

                        // 組合重設連結
                        string resetUrl =
                            $"{baseUrl.TrimEnd('/')}{resetPath}?token={Uri.EscapeDataString(token)}";

                        // 建立 Email 內容
                        string emailBody = $"""
                            <h2>MarketPie 市集派｜重設密碼</h2>
                            <p>您好：</p>
                            <p>我們收到您的密碼重設申請。</p>
                            <p>請點擊以下連結設定新密碼：</p>
                            <p><a href="{resetUrl}">點此重設密碼</a></p>
                            <p>此連結將於 10 分鐘後失效且只能使用一次。</p>
                            <p>如果不是您本人提出申請，請忽略此封郵件。</p>
                            <p>市集派團隊</p>
                            """;

                        // 更新 Token
                        lockedAccount.PasswordResetTokenHash = tokenHash;
                        lockedAccount.PasswordResetExpiresAt =DateTime.UtcNow.AddMinutes(10);
                        lockedAccount.PasswordResetUsedAt = null;

                        await _context.SaveChangesAsync();

                        // 寄送 Email，如果 SMTP 拋出例外，會進入 catch 回滾交易
                        await _emailService.SendEmailAsync(
                            lockedAccount.AccountEmail,
                            "[MarketPie 市集派] 重設密碼通知",
                            emailBody);

                        // 寄送成功後才正式提交
                        await transaction.CommitAsync();
                        return true;
                    }
                    catch
                    {
                        if (transaction.GetDbTransaction().Connection != null)
                        {
                            await transaction.RollbackAsync();
                        }
                        
                        throw;
                    }
                });
        }


        // 重設密碼
        public async Task<string> ResetPasswordAsync(CResetPasswordDTO dto, CEnums.LoginType loginType)
        {
            // 將使用者提供的 Token 轉成 SHA-256 雜湊
            string tokenHash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(dto.Token)));
            // 使用 Transaction 與 SQL Server 的 UPDLOCK , HOLDLOCK 來避免同一個 Token 同時被使用
            await using var transaction = await _context.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
            // 查詢 Token 對應的帳號
            Account? account = await _context.Accounts.FromSqlInterpolated($@"
                SELECT * FROM Accounts WITH (UPDLOCK, HOLDLOCK)
                WHERE PasswordResetTokenHash = {tokenHash}")
                .FirstOrDefaultAsync();
            // 取得目前時間(UTC)
            DateTime now = DateTime.UtcNow;
            // 檢查 Token 是否存在、過期或已使用
            if (account == null ||
                account.PasswordResetExpiresAt == null ||
                account.PasswordResetExpiresAt <= now ||
                account.PasswordResetUsedAt != null)
            {
                return "重設密碼連結無效或已過期";
            }
            // 停權與停用的帳號不允許重設密碼
            if (account.Status == (int)CEnums.AccountStatus.停權 ||
                account.Status == (int)CEnums.AccountStatus.停用)
            {
                return "此帳號目前無法重設密碼，若有疑問請聯繫客服";
            }
            // 查詢帳號所屬身分
            int? roleId = await GetAccountRoleIdAsync(account.AccountId, loginType);
            // 身分不符合申請入口，不寄信
            if (!roleId.HasValue || !CanLogin(roleId.Value, loginType))
            {
                return "重設密碼連結無效或已過期";
            }
            // 檢查新密碼是否與目前的密碼相同
            if (_pService.VerifyPassword(dto.NewPassword, account.Password))
            {
                return "新密碼不可與目前的密碼相同";
            }
            if (account.PasswordResetExpiresAt <= DateTime.UtcNow)
            {
                return "重設密碼連結無效或已過期";
            }
            // 用 BCrypt 儲存新密碼
            account.Password = _pService.HashPassword(dto.NewPassword);
            account.MustChangePassword = false;
            // 如果帳號原本被封鎖，重設成功後解除封鎖
            if (account.Status == (int)CEnums.AccountStatus.封鎖)
            {
                account.Status = (int)CEnums.AccountStatus.正常;
            }
            // 重設密碼成功後，重置連續密碼錯誤次數
            _context.Set<LogInLog>().Add(new LogInLog
            {
                AccountId = account.AccountId,
                LogInTime = DateTime.UtcNow,
                IsSuccess = false,
                FailureReason = CLoginLogService.PasswordReset
            });
            // 將 Token 改為已使用
            account.PasswordResetUsedAt = DateTime.UtcNow;
            // 清除 Token，避免再次使用
            account.PasswordResetTokenHash = null;
            account.PasswordResetExpiresAt = null;
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
            return "";
        }
        // 檢查帳密與狀態
        public string CheckLogin(Account? account, string password)
        {
            if (account == null)
                return "帳號或密碼有誤";
            string statusMessage = CheckAccountStatus(account);
            if (!string.IsNullOrEmpty(statusMessage))
                return statusMessage;
            if (!_pService.VerifyPassword(password, account.Password))
                return "帳號或密碼有誤";
            return "";
        }
        public string CheckAccountStatus(Account account)
        {
            switch ((CEnums.AccountStatus)account.Status)
            {
                case CEnums.AccountStatus.正常:
                    return "";

                case CEnums.AccountStatus.停權:
                    return "此帳號已被停權，若有疑問請聯繫客服";

                case CEnums.AccountStatus.封鎖:
                    return "此帳號已被封鎖，請透過忘記密碼功能解除封鎖";

                case CEnums.AccountStatus.停用:
                    return "此帳號已停用，若有疑問請聯繫客服";

                default:
                    return "此帳號目前無法登入";
            }
        }
    }
}
