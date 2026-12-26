
namespace prjMarketPie.Services
{
    public class ExpiryBackgroundService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<ExpiryBackgroundService> _logger;

        public ExpiryBackgroundService(
            IServiceScopeFactory scopeFactory,
            ILogger<ExpiryBackgroundService> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(
            CancellationToken stoppingToken)
        {
            // 網站啟動後先執行一次，
            // 之後每隔 5 分鐘執行一次
            using PeriodicTimer timer =
                new(TimeSpan.FromMinutes(5));

            try
            {
                do
                {
                    // 工作一：處理補件逾期
                    try
                    {
                        using var scope = _scopeFactory.CreateScope();

                        var correctionService = scope.ServiceProvider
                            .GetRequiredService<MarketCorrectionExpiryService>();

                        int count =
                            await correctionService.ProcessExpiredCorrectionsAsync();

                        if (count > 0)
                        {
                            _logger.LogInformation(
                                "已自動處理 {Count} 場補件逾期市集",
                                count);
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(
                            ex,
                            "自動處理補件逾期市集時發生錯誤");
                    }

                    // 工作二：處理市集活動過期
                    try
                    {
                        using var scope = _scopeFactory.CreateScope();

                        var marketService = scope.ServiceProvider
                            .GetRequiredService<OrganizerMarketService>();

                        int count = await marketService.ExpireMarketsAsync();

                        if (count > 0)
                        {
                            _logger.LogInformation(
                                "已自動更新 {Count} 場市集為已過期",
                                count);
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(
                            ex,
                            "自動更新市集過期狀態時發生錯誤");
                    }
                }
                while (await timer.WaitForNextTickAsync(stoppingToken));
            }
            catch (OperationCanceledException)
                when (stoppingToken.IsCancellationRequested)
            {
                // 網站正常關閉，結束背景工作
            }
        }
    }
}
