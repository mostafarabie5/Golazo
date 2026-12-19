using AutoMapper;
using Golazo.Backend.Application.Dtos;
using Golazo.Backend.Application.Interfaces.UseCases.Linesmen;
using Golazo.Backend.Application.Utils;
using Golazo.Backend.Domain.Entities;
using Golazo.Backend.Domain.Interfaces;
using System.Linq.Expressions;

namespace Golazo.Backend.Application.UseCases.Linesmen
{
    public class GetLinesmenUseCase : IGetLinesmenUseCase
    {
        private readonly ILinesmanRepository _linesmanRepository;
        private readonly IMapper _mapper;

        public GetLinesmenUseCase(ILinesmanRepository linesmanRepository, IMapper mapper)
        {
            _linesmanRepository = linesmanRepository;
            _mapper = mapper;
        }

        public async Task<PaginatedResultDto<LinesmanInfoDto>> ExecuteAsync(GetLinesmanFilterDto filter)
        {
            Expression<Func<Linesman, bool>> predicate = r => (string.IsNullOrEmpty(filter.Name) || r.Name.Contains(filter.Name)) &&
            (filter.IsInternational == null || filter.IsInternational == r.IsInternational);

            var linesmen = await _linesmanRepository.GetAllAsync(
                predicate: predicate,
                page: filter.Page,
                count: filter.PageSize,
                orderBy: SortExpressions.OrderLinesman(filter.OrderBy),
                descending: filter.Descending
                );

            int totalCount = await _linesmanRepository.GetCount(predicate);

            return new PaginatedResultDto<LinesmanInfoDto>()
            {
                Items = _mapper.Map<List<LinesmanInfoDto>>(linesmen),
                PageIndex = filter.Page,
                PageSize = filter.PageSize,
                TotalCount = totalCount,
            };
        }
    }
}
