using System.ComponentModel.DataAnnotations;

namespace Golazo.Backend.Presentation.ViewModels
{
    public class LoginUserVM
    {
        public string? Email { get; set; }
        [EmailOrUsernameLogin]
        public string? UserName { get; set; }
        [Required(ErrorMessage = "Password is required")]
        public string Password { get; set; } = null!;
    }

    public class EmailOrUsernameLogin : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var vm = (LoginUserVM)validationContext.ObjectInstance;
            if (vm.Email == null && value == null)
                return new ValidationResult("Email or Username are required");
            return ValidationResult.Success;
        }
    }
}
