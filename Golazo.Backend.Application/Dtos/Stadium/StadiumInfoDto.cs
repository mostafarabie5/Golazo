namespace Golazo.Backend.Application.Dtos
{
    public class StadiumInfoDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public int Capacity { get; set; }
        public List<SeatInfoDto>? Seats { get; set; }
    }
}
