namespace Golazo.Backend.Application.UseCases.Reservations.CreateReservation
{
    public class CreateReservationDto
    {
        public Guid MatchId { get; set; }
        public Guid UserId { get; set; }
        public Guid SeatId { get; set; }
        public string CreditCardNumber { get; set; } = null!;
        public string PinNumber { get; set; } = null!;
    }
}
