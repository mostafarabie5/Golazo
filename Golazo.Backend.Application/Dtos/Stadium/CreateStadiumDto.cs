namespace Golazo.Backend.Application.Dtos
{
    public class CreateStadiumDto
    {
        public string Name { get; set; } = null!;
        public int NumberOfRows { get; set; }
        public int SeatsPerRow { get; set; }
    }
}
