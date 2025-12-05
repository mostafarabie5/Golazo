using System.ComponentModel.DataAnnotations;

namespace Golazo.Backend.Domain.Entities
{
    public class Stadium : BaseEntity
    {
        public string Name { get; set; } = null!;
        [Range(0, 180000)]
        public int Capacity { get; set; }

        public ICollection<Team> Teams = new List<Team>();
        public ICollection<Seat> Seats = new List<Seat>();
        public ICollection<Match> Matches = new List<Match>();
    }
}
