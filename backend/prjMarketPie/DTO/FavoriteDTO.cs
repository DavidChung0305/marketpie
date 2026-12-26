namespace prjMarketPie.DTO
{
    // GET /api/favorites/markets 的一筆收藏：探索頁卡片欄位，加上活動狀態與收藏時間
    public class FavoriteMarketDTO : MarketListItemDTO
    {
        // upcoming 即將開始、ongoing 進行中、ended 已結束、unavailable 已下架（不能點進詳情）
        public string State { get; set; } = null!;

        public DateTime FavoritedTime { get; set; }
    }
}
