using System.ComponentModel.DataAnnotations;

namespace Golazo.Backend.Presentation.ViewModels
{
    public class ConfirmEmailVm
    {
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "Otp is required")]
        [StringLength(10, MinimumLength = 2)]
        public string Otp { get; set; } = null!;
    }
}
