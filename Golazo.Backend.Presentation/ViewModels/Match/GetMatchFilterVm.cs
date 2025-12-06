using Golazo.Backend.Domain.Enums.Sorting;

namespace Golazo.Backend.Presentation.ViewModels
{
    public class GetMatchFilterVm
    {
        public string? HomeTeam { get; set; }
        public string? AwayTeam { get; set; }
        public string? Stadium { get; set; }
        public string? Referee { get; set; }
        public string? Linesman1 { get; set; }
        public string? Linesman2 { get; set; }
        public MatchOrderBy? OrderBy { get; set; }
        public bool Descending { get; set; } = false;
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
