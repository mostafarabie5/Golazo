namespace Golazo.Backend.Application.Dtos
{
    public class SeatStatusDto
    {
        public Guid Id { get; set; }
        public int RowNumber { get; set; }
        public int SeatNumber { get; set; }
        public bool IsReserved { get; set; }
    }
}
