namespace Golazo.Backend.Presentation.Responses
{
    public class MatchInfoResponse
    {
        public Guid Id { get; set; }
        public TeamInfoResponse HomeTeam { get; set; } = null!;
        public TeamInfoResponse AwayTeam { get; set; } = null!;
        public StadiumInfoResponse Stadium { get; set; } = null!;
        public RefereeInfoResponse Referee { get; set; } = null!;
        public LinesmanInfoResponse Linesman1 { get; set; } = null!;
        public LinesmanInfoResponse Linesman2 { get; set; } = null!;
        public DateTimeOffset ScheduledDateTime { get; set; }
    }
}
