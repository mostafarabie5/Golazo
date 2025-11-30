namespace Golazo.Backend.Application.Exceptions
{
    public class FormClosedException : Exception
    {
        public FormClosedException(string message, Exception innerException) : base(message, innerException)
        {
        }

        public FormClosedException(string message) : base(message)
        {
        }
    }
}
