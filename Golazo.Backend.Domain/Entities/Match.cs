using Golazo.Backend.Domain.Common;
﻿namespace Golazo.Backend.Domain.Entities
{
    public class Match : AuditableEntity
    {
        public Guid HomeTeamId { get; set; }
        public Guid AwayTeamId { get; set; }
        public Guid StadiumId { get; set; }
        public DateTimeOffset ScheduledDateTime { get; set; }

        public Guid RefereeId { get; set; }
        public Guid Linesman1Id { get; set; }
        public Guid Linesman2Id { get; set; }

        public Team HomeTeam { get; set; } = null!;
        public Team AwayTeam { get; set; } = null!;
        public Stadium Stadium { get; set; } = null!;
        public Referee Referee { get; set; } = null!;
        public Linesman Linesman1 { get; set; } = null!;
        public Linesman Linesman2 { get; set; } = null!;
        public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
    }
}
