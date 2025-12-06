using System.ComponentModel.DataAnnotations;

namespace Golazo.Backend.Domain.Entities
{
    public class Stadium : BaseEntity
    {
        public string Name { get; set; } = null!;
        public int NumberOfRows { get; set; }
        public int SeatsPerRow { get; set; }

        public ICollection<Team> Teams = new List<Team>();
        public ICollection<Seat> Seats = new List<Seat>();
        public ICollection<Match> Matches = new List<Match>();
    }
}
