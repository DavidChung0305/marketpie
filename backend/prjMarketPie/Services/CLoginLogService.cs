using Microsoft.EntityFrameworkCore;
using prjMarketPie.Models;

namespace prjMarketPie.Services
{
    public class CLoginLogService
    {
        public const string InvalidPassword = "InvalidPassword";
        public const string PasswordReset = "PasswordReset";
        private readonly MarketpiedbContext _context;
        public CLoginLogService(MarketpiedbContext context)
        {
            _context = context;
        }

        // 新增登入紀錄
        public void AddLoginLog(int accountId, bool isSuccess, string? failureReason = null, string? ipAddress = null)
        {
            LogInLog log = new LogInLog
            {
                AccountId = accountId,
                LogInTime = DateTime.UtcNow,
                IsSuccess = isSuccess,
                FailureReason = failureReason,
                Ipaddress = ipAddress
            };
            _context.Set<LogInLog>().Add(log);
        }

        // 計算最近連續密碼錯誤次數
        public async Task<int> GetConsecutiveFailedCountAsync(int accountId)
        { 
            var logs = await _context.Set<LogInLog>()
                .AsNoTracking()
                .Where(x => x.AccountId == accountId)
                .OrderByDescending(x => x.LogInTime)
                .ThenByDescending(x => x.LogInLogId)
                .Select(x => new
                {
                    x.IsSuccess,
                    x.FailureReason
                })
                .Take(5)
                .ToListAsync();
            int count = 0;
            foreach (var log in logs)
            {
                if (log.IsSuccess || log.FailureReason != InvalidPassword)
                { 
                    break; 
                }
                count++;
            }
            return count;
        }
    }
}
