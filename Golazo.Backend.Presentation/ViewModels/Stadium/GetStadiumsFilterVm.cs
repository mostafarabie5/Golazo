using Golazo.Backend.Domain.Enums.Sorting;

namespace Golazo.Backend.Presentation.ViewModels
{
    public class GetStadiumsFilterVm
    {
        public string? Name { get; set; } = null!;
        public bool Descending = false;
        public StadiumOrderBy? OrderBy { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
