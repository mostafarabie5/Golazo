using AutoMapper;
using Golazo.Backend.Application.Dtos;
using Golazo.Backend.Application.Interfaces.UseCases.Referees;
using Golazo.Backend.Application.Utils;
using Golazo.Backend.Domain.Entities;
using Golazo.Backend.Domain.Interfaces;
using System.Linq.Expressions;

namespace Golazo.Backend.Application.UseCases.Referees
{
    public class GetRefereesUseCase : IGetRefereesUseCase
    {
        private readonly IRefereeRepository _refereeRepository;
        private readonly IMapper _mapper;

        public GetRefereesUseCase(IRefereeRepository refereeRepository, IMapper mapper)
        {
            _refereeRepository = refereeRepository;
            _mapper = mapper;
        }

        public async Task<PaginatedResultDto<RefereeInfoDto>> ExecuteAsync(GetRefereeFilterDto filter)
        {
            Expression<Func<Referee, bool>> predicate = r => (string.IsNullOrEmpty(filter.Name) || r.Name.Contains(filter.Name)) &&
            (filter.IsInternational == null || filter.IsInternational == r.IsInternational);

            var referees = await _refereeRepository.GetAllAsync(
                predicate: predicate,
                page: filter.Page,
                count: filter.PageSize,
                orderBy: SortExpressions.OrderReferees(filter.OrderBy),
                descending: filter.Descending
                );

            int totalCount = await _refereeRepository.GetCount(predicate);

            return new PaginatedResultDto<RefereeInfoDto>()
            {
                Items = _mapper.Map<List<RefereeInfoDto>>(referees),
                PageIndex = filter.Page,
                PageSize = filter.PageSize,
                TotalCount = totalCount,
            };
        }
    }
}
