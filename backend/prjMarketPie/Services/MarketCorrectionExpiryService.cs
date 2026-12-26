using prjMarketPie.Helpers;
using Microsoft.EntityFrameworkCore;
using prjMarketPie.Models;
using System.Data;

namespace prjMarketPie.Services
{
    public class MarketCorrectionExpiryService
    {
        private readonly MarketpiedbContext _context;
        private readonly ILogger<MarketCorrectionExpiryService> _logger;

        public MarketCorrectionExpiryService(
            MarketpiedbContext context,
            ILogger<MarketCorrectionExpiryService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<int> ProcessExpiredCorrectionsAsync()
        {
            DateTime now = TaiwanTime.Now;

            // 先取得符合逾期條件的市集 ID
            var expiredMarketIds = await _context.Markets
                .AsNoTracking()
                .Where(m =>
                    m.ReviewStatus == 2 &&
                    m.CorrectionDeadline != null &&
                    m.CorrectionDeadline <= now)
                .Select(m => m.MarketId)
                .ToListAsync();

            int processedCount = 0;

            foreach (int marketId in expiredMarketIds)
            {
                try
                {
                    // 每場市集獨立交易
                    await using var transaction = await _context.Database
                        .BeginTransactionAsync(IsolationLevel.Serializable);

                    try
                    {
                        // 在交易內重新檢查狀態，避免處理已重新送審的市集
                        var market = await _context.Markets
                            .FirstOrDefaultAsync(m =>
                                m.MarketId == marketId &&
                                m.ReviewStatus == 2 &&
                                m.CorrectionDeadline != null &&
                                m.CorrectionDeadline <= TaiwanTime.Now);

                        if (market == null)
                        {
                            await transaction.RollbackAsync();
                            continue;
                        }

                        var activeUsages = await _context.ListingCreditUsages
                            .Where(u =>
                                u.MarketId == marketId &&
                                u.ReturnedTime == null)
                            .ToListAsync();

                        if (activeUsages.Count != 1)
                        {
                            throw new InvalidOperationException(
                                $"市集 {marketId} 的刊登額度使用紀錄異常，" +
                                $"目前有 {activeUsages.Count} 筆未歸還紀錄");
                        }

                        DateTime processedTime = TaiwanTime.Now;

                        // 補件逾期：自動審核不通過
                        market.ReviewStatus = 4;
                        market.ReviewNote = "補件期限已過，系統自動審核不通過";
                        market.ReviewedTime = processedTime;
                        market.UpdatedTime = processedTime;

                        // 歸還原本扣除的刊登額度
                        activeUsages[0].ReturnedTime = processedTime;
                        activeUsages[0].ReturnReason = "補件逾期";

                        await _context.SaveChangesAsync();
                        await transaction.CommitAsync();

                        processedCount++;
                    }
                    catch
                    {
                        await transaction.RollbackAsync();
                        throw;
                    }
                }
                catch (Exception ex)
                {
                    // 避免失敗的實體狀態留在 DbContext 中
                    _context.ChangeTracker.Clear();

                    // 記錄異常，繼續處理下一場
                    _logger.LogError(
                        ex,
                        "處理市集 {MarketId} 補件逾期時發生錯誤",
                        marketId);
                }
            }

            return processedCount;
        }
    }
}