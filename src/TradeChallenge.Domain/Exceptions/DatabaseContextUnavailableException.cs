namespace TradeChallenge.Domain.Exceptions
{
    public class DatabaseContextUnavailableException : Exception
    {
        public DatabaseContextUnavailableException(string context) 
            : base("${context} is unavailable for this program")
        {
            
        }
    }
}