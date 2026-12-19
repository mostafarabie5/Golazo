using Golazo.Backend.Domain.Common;
﻿namespace Golazo.Backend.Domain.Entities
{
    public class Linesman : AuditableEntity
    {
        public string Name { get; set; } = null!;
        public bool IsInternational { get; set; }

        public ICollection<Match> Matches { get; set; } = new List<Match>();
    }
}
