using System.ComponentModel.DataAnnotations;

namespace Golazo.Backend.Presentation.ViewModels.Auth
{
    public class ResendEmailVerificationCodeVm
    {
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress]
        public string Email { get; set; } = null!;
    }
}
