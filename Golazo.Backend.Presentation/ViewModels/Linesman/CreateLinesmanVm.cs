using System.ComponentModel.DataAnnotations;

namespace Golazo.Backend.Presentation.ViewModels
{
    public class CreateLinesmanVm
    {
        [Required(ErrorMessage = "Name is Required")]
        [StringLength(500)]
        public string Name { get; set; } = null!;
        [Required]
        public bool IsInternational { get; set; } = false;
    }
}
