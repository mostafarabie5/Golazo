using Golazo.Backend.Domain.Enums.Sorting;

namespace Golazo.Backend.Presentation.ViewModels
{
    public class GetLinesmanFilterVm
    {
        public string? Name { get; set; }
        public bool? IsInternational { get; set; }
        public RefereeOrderBy? OrderBy { get; set; }
        public bool Descending { get; set; } = false;
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
