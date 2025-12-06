namespace Golazo.Backend.Presentation.Responses
{
    public class StadiumInfoResponse
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public int Capacity { get; set; }
        public List<SeatInfoResponse>? Seats { get; set; }
    }
}
