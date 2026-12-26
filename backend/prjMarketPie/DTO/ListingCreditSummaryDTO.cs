namespace prjMarketPie.DTO
{
    public class ListingCreditSummaryDTO
    {
        // 目前可用的刊登額度總數
        public int AvailableCredits { get; set; }

        // 最近到期的日期，沒有可用額度時為 null
        public DateTime? NearestExpireDate { get; set; }

        // 最近到期的剩餘額度數量
        public int NearestExpireCredits { get; set; }
    }
}
