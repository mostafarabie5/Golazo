using Golazo.Backend.Domain.Common;
﻿namespace Golazo.Backend.Domain.Entities
{
    public class Reservation : AuditableEntity
    {
        public Guid MatchId { get; set; }
        public Guid SeatId { get; set; }
        public Guid UserId { get; set; }

        public string CreditCardNumber { get; set; } = null!;
        public string PinNumber { get; set; } = null!;
        public Match Match { get; set; } = null!;
        public Seat Seat { get; set; } = null!;
    }
}
