using Golazo.Backend.Domain.Enums.Sorting;

namespace Golazo.Backend.Application.UseCases.Linesmen.GetLinesmen
{
    public class GetLinesmanFilterDto
    {
        public string? Name { get; set; }
        public bool? IsInternational { get; set; }
        public LinesmanOrderBy? OrderBy { get; set; }
        public bool Descending { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
    }
}
