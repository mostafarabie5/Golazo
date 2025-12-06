namespace Golazo.Backend.Application.Dtos
{
    public class CreateMatchDto
    {
        public Guid HomeTeamId { get; set; }
        public Guid AwayTeamId { get; set; }
        public Guid StadiumId { get; set; }
        public Guid RefereeId { get; set; }
        public Guid Linesman1Id { get; set; }
        public Guid Linesman2Id { get; set; }

        public DateTimeOffset ScheduledDateTime { get; set; }
    }
}
