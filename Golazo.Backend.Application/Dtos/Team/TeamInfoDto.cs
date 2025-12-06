namespace Golazo.Backend.Application.Dtos
{
    public class TeamInfoDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public string Logo { get; set; } = null!;
        public StadiumInfoDto Stadium { get; set; } = null!;
    }
}
