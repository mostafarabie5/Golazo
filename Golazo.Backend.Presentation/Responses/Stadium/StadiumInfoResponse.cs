namespace Golazo.Backend.Presentation.Responses
{
    public class StadiumInfoResponse
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public int NumberOfRows { get; set; }
        public int SeatsPerRow { get; set; }
    }
}
