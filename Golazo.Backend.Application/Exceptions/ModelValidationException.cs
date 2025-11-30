namespace Golazo.Backend.Application.Exceptions
{
    public class ModelValidationException : Exception
    {
        public Dictionary<string, string[]> Errors { get; }

        public ModelValidationException(Dictionary<string, string[]> errors)
        {
            Errors = errors;
        }
    }
}
