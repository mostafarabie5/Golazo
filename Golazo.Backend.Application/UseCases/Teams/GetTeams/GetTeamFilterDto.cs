using Golazo.Backend.Domain.Enums.Sorting;

namespace Golazo.Backend.Application.UseCases.Teams.GetTeams
{
    public class GetTeamFilterDto
    {
        public string? Name { get; set; }
        public string? Stadium { get; set; }
        public TeamOrderBy? OrderBy { get; set; }
        public bool Descending { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
    }
}
