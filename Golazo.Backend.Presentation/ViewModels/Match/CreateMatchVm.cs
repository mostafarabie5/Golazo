using Golazo.Backend.Application.Validations;
using System.ComponentModel.DataAnnotations;

namespace Golazo.Backend.Presentation.ViewModels
{
    public class CreateMatchVm
    {

        [Required(ErrorMessage = "The Home Team is required.")]
        public Guid HomeTeamId { get; set; }

        [Required(ErrorMessage = "The Away Team is required.")]
        [DifferentTeam]
        public Guid AwayTeamId { get; set; }

        [Required(ErrorMessage = "The Match Venue (Stadium) is required.")]
        public Guid StadiumId { get; set; }

        [Required(ErrorMessage = "The Main Referee is required.")]
        public Guid RefereeId { get; set; }

        [Required(ErrorMessage = "The First Linesman is required.")]
        public Guid Linesman1Id { get; set; }

        [Required(ErrorMessage = "The Second Linesman is required.")]
        [DifferentLinesman]
        public Guid Linesman2Id { get; set; }

        [Required(ErrorMessage = "The Scheduled Date and Time is required.")]
        [FutureDate(ErrorMessage = "The date must be in future")]
        public DateTimeOffset ScheduledDateTime { get; set; }
    }

    public class DifferentTeam : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            CreateMatchVm obj = (CreateMatchVm)validationContext.ObjectInstance;
            if ((Guid)value! == obj.HomeTeamId)
                return new ValidationResult("Home Team and Away Team should be different");
            return ValidationResult.Success;
        }
    }

    public class DifferentLinesman : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            CreateMatchVm obj = (CreateMatchVm)validationContext.ObjectInstance;
            if ((Guid)value! == obj.Linesman1Id)
                return new ValidationResult("Two Linesman should be different");
            return ValidationResult.Success;
        }
    }
}
