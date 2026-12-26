namespace prjMarketPie.Helpers
{
    // 統一提供台灣時間；主機在哪個時區都一樣
    public static class TaiwanTime
    {
        // 台灣的時區；Windows 上的名稱是 "Taipei Standard Time"
        private static readonly TimeZoneInfo Zone =
            TimeZoneInfo.FindSystemTimeZoneById("Taipei Standard Time");

        // 現在的台灣時間：把 UTC 換算到台灣時區
        public static DateTime Now =>
            TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, Zone);

        // 今天（台灣）的 0 點
        public static DateTime Today => Now.Date;
    }
}