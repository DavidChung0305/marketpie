
using Microsoft.Extensions.Caching.Memory;

namespace prjMarketPie.Services
{
    public class CRateLimitResult
    {
        public bool Allowed { get; set; }
        public TimeSpan RetryAfter { get; set; }
    }

    public class CRateLimitService
    {
        private readonly IMemoryCache _cache;

        // 共用鎖，保護記錄讀寫與限制檢查
        private readonly SemaphoreSlim _slim = new(1, 1);

        // 同一個操作執行期間的 Key
        private readonly HashSet<string> _processing = new();

        private static string GetCacheKey(string key)
        {
            return "RateLimit:" + key;
        }

        private List<DateTime> GetRecords(string key)
        {
            return _cache.Get<List<DateTime>>(GetCacheKey(key)) ?? new List<DateTime>();
        }

        public CRateLimitService(IMemoryCache cache)
        {
            _cache = cache;
        }

        // 檢查限制，成功時保留執行權
        public async Task<CRateLimitResult> TryAcquireAsync(
            string key,
            int maxAttempts,
            TimeSpan window,
            TimeSpan cooldown)
        {
            if (string.IsNullOrWhiteSpace(key))
                throw new ArgumentException("Rate Limit Key 不可為空");

            if (maxAttempts <= 0 || window <= TimeSpan.Zero || cooldown < TimeSpan.Zero)
                throw new ArgumentException("Rate Limit 規則設定不正確");

            key = key.Trim().ToLowerInvariant();

            await _slim.WaitAsync();

            try
            {
                if (_processing.Contains(key))
                {
                    return new CRateLimitResult
                    {
                        Allowed = false,
                        RetryAfter = TimeSpan.FromSeconds(1),
                    };
                }

                List<DateTime> records = GetRecords(key);
                DateTime now = DateTime.UtcNow;
                records.RemoveAll(t => now - t >= window);

                if (records.Count >= maxAttempts)
                {
                    DateTime earliest = records.Min();

                    return new CRateLimitResult
                    {
                        Allowed = false,
                        RetryAfter = earliest.Add(window) - now
                    };
                }

                if (records.Count > 0)
                {
                    DateTime latest = records.Max();
                    TimeSpan remaining = latest.Add(cooldown) - now;

                    if (remaining > TimeSpan.Zero)
                    {
                        return new CRateLimitResult
                        {
                            Allowed = false,
                            RetryAfter = remaining
                        };
                    }
                }

                _processing.Add(key);

                return new CRateLimitResult
                {
                    Allowed = true
                };
            }
            finally
            {
                _slim.Release();
            }
        }

        // 操作成功後記錄一次
        public async Task RecordSuccessAsync(string key, TimeSpan window)
        {
            key = key.Trim().ToLowerInvariant();

            await _slim.WaitAsync();

            try
            {
                List<DateTime> records = GetRecords(key);
                DateTime now = DateTime.UtcNow;

                records.RemoveAll(t => now - t >= window);
                records.Add(now);

                // 紀錄保留到最後一筆成功操作超過時間區間
                DateTime expiresAt = records.Max().Add(window);

                _cache.Set(
                    GetCacheKey(key),
                    records,
                    new MemoryCacheEntryOptions
                    {
                        AbsoluteExpiration = new DateTimeOffset(expiresAt, TimeSpan.Zero)
                    });

                _processing.Remove(key);
            }
            finally
            {
                _slim.Release();
            }
        }

        // 操作失敗時釋放(不計次)
        public async Task ReleaseAsync(string key)
        {
            key = key.Trim().ToLowerInvariant();

            await _slim.WaitAsync();

            try
            {
                _processing.Remove(key);
            }
            finally
            {
                _slim.Release();
            }
        }

        // 統一執行操作，確保成功記錄、失敗釋放
        public async Task<CRateLimitResult> ExecuteAsync(
            string key,
            int maxAttempts,
            TimeSpan window,
            TimeSpan cooldown,
            Func<Task<bool>> action)
        {
            if (action == null)
                throw new ArgumentNullException(nameof(action));

            CRateLimitResult result = await TryAcquireAsync(
                key,
                maxAttempts,
                window,
                cooldown);

            if (!result.Allowed)
                return result;

            bool success = false;

            try
            {   // 由執行結果決定是否成功
                success = await action();
                return result;
            }
            finally
            {
                try
                {
                    if (success)
                    {
                        await RecordSuccessAsync(key, window);
                    }
                }
                finally
                {   // 不論成功、失敗或發生例外，都釋放執行權
                    await ReleaseAsync(key);
                }
            }
        }
    }
}
