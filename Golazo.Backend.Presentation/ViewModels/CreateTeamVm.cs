namespace Golazo.Backend.Presentation.ViewModels
{
    public class CreateTeamVm
    {
        public string Name { get; set; } = null!;
        public string Logo { get; set; } = null!;
        public Guid StadiumId { get; set; }
    }
}
