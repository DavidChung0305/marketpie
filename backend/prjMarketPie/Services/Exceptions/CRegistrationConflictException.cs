namespace prjMarketPie.Services.Exceptions
{
    public class CRegistrationConflictException : Exception
    {
        public string ErrorCode { get; }
        public CRegistrationConflictException(string errorCode, string message) : base(message)
        { 
            ErrorCode = errorCode;
        }
    }
}
