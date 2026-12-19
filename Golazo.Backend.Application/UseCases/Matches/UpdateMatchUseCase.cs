using AutoMapper;
using Golazo.Backend.Application.Dtos;
using Golazo.Backend.Application.Exceptions;
using Golazo.Backend.Application.Interfaces.UseCases.Matches;
using Golazo.Backend.Domain.Interfaces;

namespace Golazo.Backend.Application.UseCases.Matches
{
    public class UpdateMatchUseCase : IUpdateMatchUseCase
    {
        private readonly IMatchRepository _matchRepository;
        private readonly ITeamRepository _teamRepository;
        private readonly IStadiumRepository _stadiumRepository;
        private readonly IRefereeRepository _refereeRepository;
        private readonly ILinesmanRepository _linesmanRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public UpdateMatchUseCase(
            IMatchRepository matchRepository,
            ITeamRepository teamRepository,
            IStadiumRepository stadiumRepository,
            IRefereeRepository refereeRepository,
            ILinesmanRepository linesmanRepository,
            IUnitOfWork unitOfWork,
            IMapper mapper)
        {
            _matchRepository = matchRepository;
            _teamRepository = teamRepository;
            _stadiumRepository = stadiumRepository;
            _refereeRepository = refereeRepository;
            _linesmanRepository = linesmanRepository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<MatchInfoDto> ExecuteAsync(Guid matchId, CreateMatchDto createMatchDto)
        {
            var homeTeam = await _teamRepository.FindOneAsync(predicate: t => t.Id == createMatchDto.HomeTeamId) ?? throw new NotFoundException("Home Team");
            var awayTeam = await _teamRepository.FindOneAsync(predicate: t => t.Id == createMatchDto.AwayTeamId) ?? throw new NotFoundException("Away Team");

            var stadium = await _stadiumRepository.FindOneAsync(predicate: t => t.Id == createMatchDto.StadiumId) ?? throw new NotFoundException("Stadium");

            var referee = await _refereeRepository.FindOneAsync(predicate: t => t.Id == createMatchDto.RefereeId) ?? throw new NotFoundException("Referee");
            var linesman1 = await _linesmanRepository.FindOneAsync(predicate: t => t.Id == createMatchDto.Linesman1Id) ?? throw new NotFoundException("Linesman 1");
            var linesman2 = await _linesmanRepository.FindOneAsync(predicate: t => t.Id == createMatchDto.Linesman2Id) ?? throw new NotFoundException("Linesman 2");

            var match = await _matchRepository.FindOneAsync(predicate: m => m.Id == matchId, tracking: true) ?? throw new NotFoundException("Match");

            _mapper.Map(createMatchDto, match);
            await _unitOfWork.SaveChangesAsync();

            match.HomeTeam = homeTeam;
            match.AwayTeam = awayTeam;
            match.Referee = referee;
            match.Linesman1 = linesman1;
            match.Linesman2 = linesman2;
            match.Stadium = stadium;

            return _mapper.Map<MatchInfoDto>(match);
        }
    }
}
