using AutoMapper;
using Golazo.Backend.Application.Dtos;
using Golazo.Backend.Application.Interfaces.UseCases.Teams;
using Golazo.Backend.Application.Utils;
using Golazo.Backend.Domain.Entities;
using Golazo.Backend.Domain.Interfaces;
using System.Linq.Expressions;

namespace Golazo.Backend.Application.UseCases.Teams
{
    public class GetTeamsUseCase : IGetTeamsUseCase
    {
        private readonly ITeamRepository _teamRepository;
        private readonly IMapper _mapper;

        public GetTeamsUseCase(ITeamRepository teamRepository, IMapper mapper)
        {
            _teamRepository = teamRepository;
            _mapper = mapper;
        }

        public async Task<PaginatedResultDto<TeamInfoDto>> ExecuteAsync(GetTeamFilterDto filter)
        {
            Expression<Func<Team, bool>> predicate = t => (string.IsNullOrEmpty(filter.Name) || t.Name.Contains(filter.Name)) &&
                (string.IsNullOrEmpty(filter.Stadium) || t.Stadium.Name.Contains(filter.Stadium));

            var teams = await _teamRepository.GetAllAsync(
                predicate: predicate,
                orderBy: SortExpressions.OrderTeam(filter.OrderBy),
                descending: filter.Descending,
                includes: t => t.Stadium);

            int totalCount = await _teamRepository.GetCount(predicate);

            var result = new PaginatedResultDto<TeamInfoDto>
            {
                Items = _mapper.Map<List<TeamInfoDto>>(teams),
                PageIndex = filter.Page,
                PageSize = filter.PageSize,
                TotalCount = totalCount
            };
            return result;
        }
    }
}
