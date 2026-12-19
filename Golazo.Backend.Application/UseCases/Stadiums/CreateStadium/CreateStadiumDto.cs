namespace Golazo.Backend.Application.UseCases.Stadiums.CreateStadium
{
    public class CreateStadiumDto
    {
        public string Name { get; set; } = null!;
        public int NumberOfRows { get; set; }
        public int SeatsPerRow { get; set; }
    }
}
