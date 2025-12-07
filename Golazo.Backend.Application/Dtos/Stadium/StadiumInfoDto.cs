namespace Golazo.Backend.Application.Dtos
{
    public class StadiumInfoDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public int NumberOfRows { get; set; }
        public int SeatsPerRow { get; set; }
    }
}
