
using Microsoft.Extensions.Caching.Memory;
using prjMarketPie.DTO;
using prjMarketPie.Services.Exceptions;
using System.Collections.Concurrent;
using System.Security.Cryptography;
using System.Text.RegularExpressions;

namespace prjMarketPie.Services
{
    public class CEmailOtpService
    {
        private readonly IMemoryCache _cache;
        private readonly CEmailService _emailService;

        private static readonly TimeSpan OtpLifeTime = TimeSpan.FromMinutes(5);
        private static readonly TimeSpan ResendCooldown = TimeSpan.FromSeconds(60);
        private const int MaxAttempts = 5;

        // 同一個 Email 的操作使用同一把鎖
        private static readonly ConcurrentDictionary<string, SemaphoreSlim> _locks = new();

        public CEmailOtpService(
            IMemoryCache cache,
            CEmailService emailService)
        {
            _cache = cache;
            _emailService = emailService;
        }

        private class RegistrationRecord
        {
            public string OtpHash { get; set; } = "";
            public DateTimeOffset ExpiresAt { get; set; }
            public DateTimeOffset LastSentAt { get; set; }
            public int FailedAttempts { get; set; }
            public bool IsVerified { get; set; }
            public string RoleType { get; set; } = "";
            public string RegistrationJson { get; set; } = "";
            public string PasswordHash { get; set; } = "";
        }

        private static string GetKey(string email)
        {
            return $"register-otp:{email.Trim().ToLowerInvariant()}";
        }

        private static SemaphoreSlim GetLock(string email)
        {
            return _locks.GetOrAdd(GetKey(email), _ => new SemaphoreSlim(1, 1));
        }

        // 第一次註冊：保存資料並寄送 OTP
        public async Task SendRegisterOtpAsync(
            string email,
            string roleType,
            string registrationJson,
            string passwordHash)
        {
            string key = GetKey(email);
            SemaphoreSlim gate = GetLock(email);
            await gate.WaitAsync();
            try
            {
                DateTimeOffset now = DateTimeOffset.UtcNow;
                _cache.TryGetValue(key, out RegistrationRecord? existing);
                if (existing != null && existing.FailedAttempts >= MaxAttempts)
                {
                    throw new InvalidOperationException("驗證碼輸入錯誤次數過多，請稍後再重新註冊");
                }
                if (existing != null && now - existing.LastSentAt < ResendCooldown)
                {
                    int remainingSeconds = (int)Math.Ceiling((ResendCooldown - (now - existing.LastSentAt)).TotalSeconds);
                    throw new InvalidOperationException($"{remainingSeconds} 秒後可再重新寄送驗證碼");
                }
                string otp = RandomNumberGenerator
                    .GetInt32(0, 1000000)
                    .ToString("D6");
                RegistrationRecord record = new RegistrationRecord
                {
                    OtpHash = BCrypt.Net.BCrypt.HashPassword(otp),
                    ExpiresAt = now.Add(OtpLifeTime),
                    LastSentAt = now,
                    FailedAttempts = existing?.FailedAttempts ?? 0,
                    RoleType = roleType,
                    RegistrationJson = registrationJson,
                    PasswordHash = passwordHash
                };
                await _emailService.SendEmailAsync(
                    email,
                    "【市集派】註冊 Email 驗證信",
                    $"""
                    <h2>市集派 Email 驗證</h2>
                    <p>您的註冊驗證碼為：</p>
                    <h1>{otp}</h1>
                    <p>驗證碼將於 5 分鐘後失效。</p>
                    <p>如果不是您本人操作，請忽略此郵件。</p>
                    """
                );
                _cache.Set(key, record, OtpLifeTime);
            }
            finally
            {
                gate.Release();
            }
        }

        // 重寄 OTP：沿用原本的註冊資料
        public async Task ResendRegisterOtpAsync(string email)
        {
            string key = GetKey(email);
            SemaphoreSlim gate = GetLock(email);
            await gate.WaitAsync();
            try
            {
                if (!_cache.TryGetValue(key, out RegistrationRecord? record)
                    || record == null)
                {
                    throw new InvalidOperationException("註冊驗證已過期，請重新填寫資料");
                }
                DateTimeOffset now = DateTimeOffset.UtcNow;
                if (record.IsVerified)
                {
                    throw new InvalidOperationException("此驗證碼已完成驗證");
                }
                if (record.FailedAttempts >= MaxAttempts)
                {
                    throw new InvalidOperationException("驗證碼輸入錯誤次數過多，請稍後再重新註冊");
                }
                if (now - record.LastSentAt < ResendCooldown)
                {
                    int remainingSeconds = (int)Math.Ceiling((ResendCooldown - (now - record.LastSentAt)).TotalSeconds);
                    throw new InvalidOperationException($"{remainingSeconds} 秒後可再重新寄送驗證碼");
                }
                string otp = RandomNumberGenerator.GetInt32(0, 1000000).ToString("D6");
                string otpHash = BCrypt.Net.BCrypt.HashPassword(otp);
                await _emailService.SendEmailAsync(
                    email,
                    "【市集派】註冊 Email 驗證信",
                    $"""
                    <h2>市集派 Email 驗證</h2>
                    <p>您的新驗證碼為：</p>
                    <h1>{otp}</h1>
                    <p>驗證碼將於 5 分鐘後失效。</p>
                    """
                );
                record.OtpHash = otpHash;
                record.ExpiresAt = DateTimeOffset.UtcNow.Add(OtpLifeTime);
                record.LastSentAt = DateTimeOffset.UtcNow;
                _cache.Set(key, record, OtpLifeTime);
            }
            finally
            {
                gate.Release();
            }
        }

        // 驗證 OTP 並使用綁定的註冊資料完成註冊
        public async Task<CRegisterOtpResultDTO> VerifyAndRegisterAsync(string email, string otp, Func<string, string, string, Task> registerAsync)
        {
            string key = GetKey(email);
            SemaphoreSlim gate = GetLock(email);
            await gate.WaitAsync();
            try
            {
                if (!_cache.TryGetValue(key, out RegistrationRecord? record) || record == null)
                {
                    return new CRegisterOtpResultDTO
                    {
                        Success = false,
                        Message = "驗證碼已過期，請重新註冊",
                        RemainingAttempts = 0
                    };
                }
                if (DateTimeOffset.UtcNow >= record.ExpiresAt)
                {
                    _cache.Remove(key);
                    return new CRegisterOtpResultDTO
                    {
                        Success = false,
                        Message = "驗證碼已過期，請重新註冊",
                        RemainingAttempts = 0
                    };
                }
                if (record.IsVerified)
                {
                    return new CRegisterOtpResultDTO
                    {
                        Success = false,
                        Message = "驗證正在處理中，請稍後再試",
                        RemainingAttempts = 0
                    };
                }
                if (record.FailedAttempts >= MaxAttempts)
                {
                    return new CRegisterOtpResultDTO
                    {
                        Success = false,
                        Message = "驗證碼輸入錯誤次數過多，請稍後再重新註冊",
                        RemainingAttempts = 0
                    };
                }

                // 驗證 OTP 格式及內容
                bool isValidOtp =
                    System.Text.RegularExpressions.Regex.IsMatch(
                        otp ?? "", @"^[0-9]{6}$") &&
                    BCrypt.Net.BCrypt.Verify(otp, record.OtpHash);

                if (!isValidOtp)
                {
                    record.FailedAttempts++;

                    int remainingAttempts =
                        Math.Max(0, MaxAttempts - record.FailedAttempts);

                    return new CRegisterOtpResultDTO
                    {
                        Success = false,
                        Message = remainingAttempts == 0
                            ? "驗證碼輸入錯誤次數過多，請稍後再重新註冊"
                            : $"驗證碼錯誤，您還可以再輸入 {remainingAttempts} 次",
                        RemainingAttempts = remainingAttempts
                    };
                }
                record.IsVerified = true;
                try
                {
                    await registerAsync(
                        record.RoleType,
                        record.RegistrationJson,
                        record.PasswordHash);
                    // 註冊成功後，刪除暫存資料
                    _cache.Remove(key);
                    return new CRegisterOtpResultDTO
                    {
                        Success = true,
                        Message = "Email 驗證成功，帳號註冊完成",
                        RemainingAttempts = MaxAttempts - record.FailedAttempts
                    };
                }
                catch (CRegistrationConflictException)
                {   // 註冊資料已被使用，清除舊的暫存資料
                    _cache.Remove(key);
                    throw;
                }
                catch
                {   // 註冊失敗，恢復驗證狀態
                    record.IsVerified = false;
                    throw;
                }
            }
            finally
            {
                gate.Release();
            }
        }
    }
}
