namespace Golazo.Backend.Presentation.Responses
{
    public class TeamInfoResponse
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public string Logo { get; set; } = null!;
        public StadiumInfoResponse Stadium { get; set; } = null!;
    }
}
