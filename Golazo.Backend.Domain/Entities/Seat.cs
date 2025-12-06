namespace Golazo.Backend.Domain.Entities
{
    public class Seat : BaseEntity
    {
        public int RowNumber { get; set; }
        public int SeatNumber { get; set; }
        public Guid StadiumId { get; set; }
        public Stadium Stadium { get; set; } = null!;
        public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
    }
}
