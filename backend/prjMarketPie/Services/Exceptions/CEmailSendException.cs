namespace prjMarketPie.Services.Exceptions
{
    public class CEmailSendException : Exception
    {
        public CEmailSendException(string message) : base(message)
        {
        }

        public CEmailSendException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}