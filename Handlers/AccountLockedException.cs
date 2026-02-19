namespace Portfolio.Api.Handlers
{
    public class AccountLockedException : Exception
    {
        public AccountLockedException(string message) : base(message)
        {
        }
    }
}
