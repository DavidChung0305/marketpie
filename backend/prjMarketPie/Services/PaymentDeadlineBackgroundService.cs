namespace prjMarketPie.Services
{
    // 攤位費繳費期限：網站啟動後先跑一次，之後每小時跑一次（寫法同 MarketReminderBackgroundService）
    public class PaymentDeadlineBackgroundService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<PaymentDeadlineBackgroundService> _logger;

        public PaymentDeadlineBackgroundService(
            IServiceScopeFactory scopeFactory,
            ILogger<PaymentDeadlineBackgroundService> logger)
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
                    var service = scope.ServiceProvider.GetRequiredService<PaymentDeadlineService>();

                    int count = await service.RunAsync();
                    if (count > 0)
                        _logger.LogInformation("已有 {Count} 筆報名逾期未繳費", count);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "處理攤位費繳費期限時發生錯誤");
                }
            }
            while (await timer.WaitForNextTickAsync(stoppingToken));
        }
    }
}
