using Golazo.Backend.Domain.Enums.Sorting;

namespace Golazo.Backend.Application.UseCases.Referees.GetReferees
{
    public class GetRefereeFilterDto
    {
        public string? Name { get; set; }
        public bool? IsInternational { get; set; }
        public RefereeOrderBy? OrderBy { get; set; }
        public bool Descending { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
    }
}
