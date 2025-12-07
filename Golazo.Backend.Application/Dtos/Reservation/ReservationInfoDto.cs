namespace Golazo.Backend.Application.Dtos
{
    public class ReservationInfoDto
    {
        public Guid Id { get; set; }
        public MatchInfoDto Match { get; set; } = null!;
        public SeatInfoDto Seat { get; set; } = null!;
        public UserInfoDto User { get; set; } = null!;
        public Guid TicketId { get; set; }
    }
}
