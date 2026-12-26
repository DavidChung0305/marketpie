using prjMarketPie.Helpers;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using prjMarketPie.Models;
using prjMarketPie.ViewModels;

namespace prjMarketPie.Services
{
    public class CLoginService
    {
        private const int MaxFailedAttempts = 5;
        // 展示帳號：密碼公開，連續輸錯也不封鎖，避免被人故意鎖住
        private readonly HashSet<string> _demoAccounts;
        private readonly CAccountService _aService;
        private readonly CCurrentPersonService _cpService;
        private readonly CLoginLogService _lglService;
        private readonly CPasswordService _pService;
        private readonly MarketpiedbContext _context;

        public CLoginService(
            CAccountService aService,
            CCurrentPersonService cpService,
            CLoginLogService lglService,
            CPasswordService pService,
            MarketpiedbContext context,
            IConfiguration configuration)
        {
            _aService = aService;
            _cpService = cpService;
            _lglService = lglService;
            _pService = pService;
            _context = context;
            _demoAccounts = new HashSet<string>(
                configuration.GetSection("DemoAccounts").Get<string[]>() ?? Array.Empty<string>(),
                StringComparer.OrdinalIgnoreCase);
        }

        // 取得登入者資料
        public CLoginPersonViewModel? GetLoginPerson(Account account)
        {
            return _cpService.GetLoginPerson(account.AccountId);
        }

        // 確認登入者是否符合登入入口
        public bool CanLogin(CEnums.LoginType loginType, CLoginPersonViewModel vm)
        {
            return _aService.CanLogin(vm.RoleId, loginType);
        }

        // 儲存登入者 Session
        public void SetLogin(CEnums.LoginType loginType, CLoginPersonViewModel vm)
        {
            _cpService.SetLogin(loginType, vm);
        }

        // 前後台共用登入流程
        public async Task<CLoginResultViewModel> LoginAsync(string email, string password, CEnums.LoginType loginType)
        {   // 統一 Email 格式
            email = email.Trim().ToLowerInvariant();

            // 避免同一帳號同時登入時漏算錯誤次數
            await using var transaction = await _context.Database.BeginTransactionAsync();

            // SQL Server 鎖定帳號資料
            Account? account = await _context.Accounts
                .FromSqlInterpolated($@"
                    SELECT * FROM Accounts WITH (UPDLOCK, HOLDLOCK)
                    WHERE AccountEmail = {email}")
                .FirstOrDefaultAsync();

            if (account == null)
            {
                await transaction.RollbackAsync();
                return LoginFailed("帳號或密碼有誤");
            }

            // 檢查帳號狀態
            string statusMessage = _aService.CheckAccountStatus(account);

            if (!string.IsNullOrEmpty(statusMessage))
            {
                await transaction.RollbackAsync();
                return LoginFailed(statusMessage);
            }

            // 取得登入者身分資料
            CLoginPersonViewModel? vm = GetLoginPerson(account);

            if (vm == null)
            {
                await transaction.RollbackAsync();
                return LoginFailed("找不到登入者資料");
            }

            // 確認登入入口是否符合帳號身分
            if (!CanLogin(loginType, vm))
            {
                await transaction.RollbackAsync();
                return LoginFailed("帳號或密碼有誤");
            }

            // 驗證密碼
            if (!_pService.VerifyPassword(password, account.Password))
            {
                return await HandleFailedPasswordAsync(account, transaction);
            }

            // 密碼正確，寫入成功登入紀錄
            _lglService.AddLoginLog(account.AccountId, true);

            // 更新最後登入時間
            account.LastLogIn = TaiwanTime.Now;

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            // 資料庫更新成功後才建立 Session
            SetLogin(loginType, vm);

            return new CLoginResultViewModel
            {
                Success = true,
                Message = "登入成功",
                FailedLoginCount = 0,
                RemainingAttempts = MaxFailedAttempts
            };
        }

        // 處理密碼錯誤及帳號封鎖
        private async Task<CLoginResultViewModel> HandleFailedPasswordAsync(Account account, IDbContextTransaction transaction)
        {   // 取得之前連續輸入錯誤的次數
            int previousCount = await _lglService.GetConsecutiveFailedCountAsync(account.AccountId);

            int failedCount = previousCount + 1;

            // 寫入密碼錯誤紀錄
            _lglService.AddLoginLog(account.AccountId, false, CLoginLogService.InvalidPassword);

            // 連續錯誤達到 5 次，封鎖帳號（展示帳號除外）
            bool isLocked = failedCount >= MaxFailedAttempts
                            && !_demoAccounts.Contains(account.AccountEmail);

            if (isLocked)
            {
                account.Status = (int)CEnums.AccountStatus.封鎖;
            }

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            // 已達封鎖門檻
            if (isLocked)
            {
                return new CLoginResultViewModel
                {
                    Success = false,
                    Message = "密碼連續錯誤 5 次，帳號已被封鎖",
                    FailedLoginCount = failedCount,
                    RemainingAttempts = 0
                };
            }

            // 尚未達到封鎖門檻；展示帳號錯誤次數可能超過上限，最少顯示 0
            int remainingAttempts = Math.Max(0, MaxFailedAttempts - failedCount);

            return new CLoginResultViewModel
            {
                Success = false,
                Message = $"帳號或密碼有誤，剩 {remainingAttempts} 次嘗試機會",
                FailedLoginCount = failedCount,
                RemainingAttempts = remainingAttempts
            };
        }

        // 登入失敗
        private static CLoginResultViewModel LoginFailed(string message)
        {
            return new CLoginResultViewModel
            {
                Success = false,
                Message = message
            };
        }
    }
}
