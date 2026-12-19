using Golazo.Backend.Domain.Enums.Sorting;

namespace Golazo.Backend.Application.UseCases.Matches.GetMatches
{
    public class GetMatchFilterDto
    {
        public string? HomeTeam { get; set; }
        public string? AwayTeam { get; set; }
        public string? Stadium { get; set; }
        public string? Referee { get; set; }
        public string? Linesman1 { get; set; }
        public string? Linesman2 { get; set; }
        public MatchOrderBy? OrderBy { get; set; }
        public bool Descending { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
    }
}
