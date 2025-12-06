using System.ComponentModel.DataAnnotations;

namespace Golazo.Backend.Presentation.ViewModels
{
    public class CreateStadiumVm
    {
        [Required(ErrorMessage = "Name is required")]
        [StringLength(300, MinimumLength = 5)]
        public string Name { get; set; } = null!;

        [Required]
        [Range(0, 200)]
        public int NumberOfRows { get; set; }

        [Required]
        [Range(0, 1000)]
        public int SeatsPerRow { get; set; }
    }
}
