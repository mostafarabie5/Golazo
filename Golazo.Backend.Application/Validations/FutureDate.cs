using System.ComponentModel.DataAnnotations;

namespace Golazo.Backend.Application.Validations
{
    public class FutureDate : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value != null)
            {
                DateTimeOffset dateTime = (DateTimeOffset)value;
                if (dateTime <= DateTimeOffset.UtcNow)
                    return new ValidationResult("The date must be in future");
            }
            return ValidationResult.Success;
        }
    }
}
