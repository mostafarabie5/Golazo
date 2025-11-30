namespace Golazo.Backend.Application.Exceptions
{
    public class ForbiddenException : Exception
    {
        public ForbiddenException(string message, Exception innerException) : base(message, innerException)
        {
        }

        public ForbiddenException(string message) : base(message)
        {
        }
    }
}
