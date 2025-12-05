namespace Golazo.Backend.Domain.Entities
{
    public class Seat : BaseEntity
    {
        public string Code { get; set; } = null!;
        public Guid StadiumId { get; set; }
        public Stadium Stadium { get; set; } = null!;
        public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
    }
}
