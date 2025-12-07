namespace Golazo.Backend.Domain.Entities
{
    public class Reservation : BaseEntity
    {
        public Guid MatchId { get; set; }
        public Guid SeatId { get; set; }
        public Guid UserId { get; set; }

        public string CreditCardNumber { get; set; } = null!;
        public string PinNumber { get; set; } = null!;
        public Guid TicketId { get; set; } = Guid.NewGuid();
        public Match Match { get; set; } = null!;
        public Seat Seat { get; set; } = null!;
        public AppUser User { get; set; } = null!;
    }
}
