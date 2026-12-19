using AutoMapper;
using Golazo.Backend.Application.Dtos;
using Golazo.Backend.Application.Exceptions;
using Golazo.Backend.Application.Interfaces.UseCases.Matches;
using Golazo.Backend.Domain.Interfaces;

namespace Golazo.Backend.Application.UseCases.Matches
{
    public class GetMatchByIdUseCase : IGetMatchByIdUseCase
    {
        private readonly IMatchRepository _matchRepository;
        private readonly IMapper _mapper;

        public GetMatchByIdUseCase(IMatchRepository matchRepository, IMapper mapper)
        {
            _matchRepository = matchRepository;
            _mapper = mapper;
        }

        public async Task<MatchInfoDto> ExecuteAsync(Guid matchId)
        {
            var matches = await _matchRepository.GetAllAsync(
                predicate: m => m.Id == matchId,
                includes: MatchIncludes.Full());

            var match = matches.FirstOrDefault();
            if (match == null)
                throw new NotFoundException("Match");
            return _mapper.Map<MatchInfoDto>(match);
        }
    }
}
