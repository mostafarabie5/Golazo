namespace Golazo.Backend.Domain.Entities
{
    public class Reservation
    {
        public Guid MatchId { get; set; }
        public Guid SeatId { get; set; }
        public Guid UserId { get; set; }

        public Match Match { get; set; } = null!;
        public Seat Seat { get; set; } = null!;
        public AppUser User { get; set; } = null!;
    }
}
