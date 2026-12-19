using Golazo.Backend.Domain.Common;
﻿namespace Golazo.Backend.Domain.Entities
{
    public class Team : AuditableEntity
    {
        public string Name { get; set; } = null!;
        public string? Logo { get; set; }
        public Guid StadiumId { get; set; }

        public Stadium Stadium { get; set; } = null!;
        public ICollection<Match> HomeMatches { get; set; } = new List<Match>();
        public ICollection<Match> AwayMatches { get; set; } = new List<Match>();
    }
}
