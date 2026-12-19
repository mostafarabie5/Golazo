using AutoMapper;
using Golazo.Backend.Application.Dtos;
using Golazo.Backend.Application.Interfaces.UseCases.Matches;
using Golazo.Backend.Application.Utils;
using Golazo.Backend.Domain.Entities;
using Golazo.Backend.Domain.Interfaces;
using System.Linq.Expressions;

namespace Golazo.Backend.Application.UseCases.Matches
{
    public class GetMatchesUseCase : IGetMatchesUseCase
    {
        private readonly IMatchRepository _matchRepository;
        private readonly IMapper _mapper;

        public GetMatchesUseCase(IMatchRepository matchRepository, IMapper mapper)
        {
            _matchRepository = matchRepository;
            _mapper = mapper;
        }

        public async Task<PaginatedResultDto<MatchInfoDto>> ExecuteAsync(GetMatchFilterDto filter)
        {
            Expression<Func<Match, bool>> predicate = m =>
            (string.IsNullOrEmpty(filter.HomeTeam) || m.HomeTeam.Name.ToLower().Contains(filter.HomeTeam.ToLower())) &&
            (string.IsNullOrEmpty(filter.AwayTeam) || m.AwayTeam.Name.ToLower().Contains(filter.AwayTeam.ToLower())) &&
            (string.IsNullOrEmpty(filter.Stadium) || m.Stadium.Name.ToLower().Contains(filter.Stadium.ToLower())) &&
            (string.IsNullOrEmpty(filter.Referee) || m.Referee.Name.ToLower().Contains(filter.Referee.ToLower())) &&
            (string.IsNullOrEmpty(filter.Linesman1) || m.Linesman1.Name.ToLower().Contains(filter.Linesman1.ToLower())) &&
            (string.IsNullOrEmpty(filter.Linesman2) || m.Linesman2.Name.ToLower().Contains(filter.Linesman2.ToLower()));

            var matches = await _matchRepository.GetAllAsync(
                predicate: predicate,
                page: filter.Page,
                count: filter.PageSize,
                includes: MatchIncludes.Full(),
                orderBy: SortExpressions.OrderMatch(filter.OrderBy),
                descending: filter.Descending);

            int totalCount = await _matchRepository.GetCount(predicate);

            return new PaginatedResultDto<MatchInfoDto>
            {
                Items = _mapper.Map<List<MatchInfoDto>>(matches),
                PageIndex = filter.Page,
                PageSize = filter.PageSize,
                TotalCount = totalCount,
            };
        }
    }
}
