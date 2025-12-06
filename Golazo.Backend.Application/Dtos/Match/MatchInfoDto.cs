namespace Golazo.Backend.Application.Dtos
{
    public class MatchInfoDto
    {
        public Guid Id { get; set; }
        public TeamInfoDto HomeTeam { get; set; } = null!;
        public TeamInfoDto AwayTeam { get; set; } = null!;
        public StadiumInfoDto Stadium { get; set; } = null!;
        public RefereeInfoDto Referee { get; set; } = null!;
        public LinesmanInfoDto Linesman1 { get; set; } = null!;
        public LinesmanInfoDto Linesman2 { get; set; } = null!;
        public DateTimeOffset ScheduledDateTime { get; set; }
    }
}
