namespace Golazo.Backend.Presentation.Responses
{
    public class ReservationInfoResponse
    {
        public Guid Id { get; set; }
        public MatchInfoResponse Match { get; set; } = null!;
        public SeatInfoResponse Seat { get; set; } = null!;
        public UserInfoResponse User { get; set; } = null!;
        public Guid TicketId { get; set; }
    }
}
