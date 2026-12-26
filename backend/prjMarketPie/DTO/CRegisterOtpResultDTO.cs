namespace prjMarketPie.DTO
{
    public class CRegisterOtpResultDTO
    {
        public bool Success { get; set; }
        public string Message { get; set; } = "";
        public int RemainingAttempts { get; set; }
    }
}
