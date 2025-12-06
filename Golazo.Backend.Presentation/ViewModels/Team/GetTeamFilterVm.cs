using Golazo.Backend.Domain.Enums.Sorting;

namespace Golazo.Backend.Presentation.ViewModels
{
    public class GetTeamFilterVm
    {
        public string? Name { get; set; }
        public string? Stadium { get; set; }
        public TeamOrderBy? OrderBy { get; set; }
        public bool Descending { get; set; } = false;
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
