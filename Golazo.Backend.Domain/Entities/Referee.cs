namespace Golazo.Backend.Domain.Entities
{
    public class Referee : BaseEntity
    {
        public string Name { get; set; } = null!;
        public bool IsInternational { get; set; } = false;

        public ICollection<Match> Matches { get; set; } = new List<Match>();
    }
}
