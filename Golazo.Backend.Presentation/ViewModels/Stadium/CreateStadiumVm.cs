using System.ComponentModel.DataAnnotations;

namespace Golazo.Backend.Presentation.ViewModels
{
    public class CreateStadiumVm
    {
        [Required(ErrorMessage = "Name is required")]
        [StringLength(300, MinimumLength = 5)]
        public string Name { get; set; } = null!;
        [Required(ErrorMessage = "Capacity is required")]
        public int Capacity { get; set; }
    }
}
