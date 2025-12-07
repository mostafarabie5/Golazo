using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace Golazo.Backend.Presentation.ViewModels
{
    public class CreateReservationVm
    {
        public Guid MatchId { get; set; }
        public Guid UserId { get; set; }
        public Guid SeatId { get; set; }

        [StringLength(20)]
        [OnlyNumberAndSpaces(ErrorMessage = "Credit card number must contain only digits and spaces.")]
        public string CreditCardNumber { get; set; } = null!;

        [StringLength(10)]
        [OnlyNumber(ErrorMessage = "PIN must contain only digits.")]
        public string PinNumber { get; set; } = null!;
    }

    internal class OnlyNumberAndSpaces : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is null) return ValidationResult.Success;
            string strValue = value.ToString()!.Trim();

            string pattern = @"^(\d{16}|(\d{4} \d{4} \d{4} \d{4}))$";

            if (Regex.IsMatch(strValue, pattern))
            {
                return ValidationResult.Success;
            }

            return new ValidationResult(ErrorMessage ??
                "Credit card must be 16 digits or 16 digits grouped in 4 with spaces.");
        }
    }

    internal class OnlyNumber : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is null) return ValidationResult.Success;
            string strValue = value.ToString()!.Trim();
            if (Regex.IsMatch(strValue, @"^[0-9]+$"))
            {
                return ValidationResult.Success;
            }
            return new ValidationResult(ErrorMessage ?? "The field must contain only numbers.");
        }
    }
}
