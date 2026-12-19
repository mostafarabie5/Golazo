using Golazo.Backend.Domain.Common;
﻿namespace Golazo.Backend.Domain.Entities
{
    public class Seat : AuditableEntity
    {
        public int RowNumber { get; set; }
        public int SeatNumber { get; set; }
        public Guid StadiumId { get; set; }
        public Stadium Stadium { get; set; } = null!;
        public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
    }
}
