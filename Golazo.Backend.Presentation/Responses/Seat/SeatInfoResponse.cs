namespace Golazo.Backend.Presentation.Responses
{
    public class SeatInfoResponse
    {
        public Guid Id { get; set; }
        public Guid StadiumId { get; set; }
        public int RowNumber { get; set; }
        public int SeatNumber { get; set; }
    }
}
