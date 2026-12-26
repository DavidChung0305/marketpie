namespace prjMarketPie.DTO
{
    public class CLoginResultDTO
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public int? FailedLoginCount { get; set; }
        public int? RemainingAttempts { get; set; }
    }
}
