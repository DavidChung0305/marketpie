namespace prjMarketPie.Services
{
    // 收藏市集的活動提醒：網站啟動後先跑一次，之後每小時跑一次（寫法同 ExpiryBackgroundService）
    public class MarketReminderBackgroundService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<MarketReminderBackgroundService> _logger;

        public MarketReminderBackgroundService(
            IServiceScopeFactory scopeFactory,
            ILogger<MarketReminderBackgroundService> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            using PeriodicTimer timer = new(TimeSpan.FromHours(1));

            do
            {
                try
                {
                    using var scope = _scopeFactory.CreateScope();
                    var service = scope.ServiceProvider.GetRequiredService<MarketReminderService>();

                    int count = await service.SendDueRemindersAsync();
                    if (count > 0)
                        _logger.LogInformation("已發出 {Count} 則收藏市集的活動提醒", count);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "發送收藏市集的活動提醒時發生錯誤");
                }
            }
            while (await timer.WaitForNextTickAsync(stoppingToken));
        }
    }
}
