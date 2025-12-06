namespace Golazo.Backend.Application.Dtos
{
    public class CreateTeamDto
    {
        public string Name { get; set; } = null!;
        public string Logo { get; set; } = null!;
        public Guid StadiumId { get; set; }
    }
}
