namespace Golazo.Backend.Application.Exceptions
{
    public class NotFoundException : Exception
    {

        public NotFoundException(string message, Exception innerException) : base(message, innerException)
        {
        }

        public NotFoundException(string name) : base($"{name} was not found.")
        {
        }
    }
}
