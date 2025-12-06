namespace Golazo.Backend.Presentation.Responses
{
    public class SeatInfoResponse
    {
        public Guid Id { get; set; }
        public string Code { get; set; } = null!;
        public Guid StadiumId { get; set; }
    }
}
