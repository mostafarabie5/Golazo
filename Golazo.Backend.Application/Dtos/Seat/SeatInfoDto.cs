namespace Golazo.Backend.Application.Dtos
{
    public class SeatInfoDto
    {
        public Guid Id { get; set; }
        public Guid StadiumId { get; set; }
        public int RowNumber { get; set; }
        public int SeatNumber { get; set; }
    }
}
