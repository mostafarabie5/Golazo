using AutoMapper;
using Golazo.Backend.Application.Dtos;
using Golazo.Backend.Application.Exceptions;
using Golazo.Backend.Application.Interfaces;
using Golazo.Backend.Application.Utils;
using Golazo.Backend.Domain.Entities;
using Golazo.Backend.Domain.Interfaces;
using Microsoft.Extensions.Logging;
using System.Linq.Expressions;

namespace Golazo.Backend.Application.UseCases
{
    public class MatchUseCase : IMatchUseCase
    {
        private readonly IMatchRepository _matchRepository;
        private readonly ITeamRepository _teamRepository;
        private readonly IStadiumRepository _stadiumRepository;
        private readonly IRefereeRepository _refereeRepository;
        private readonly ILinesmanRepository _linesmanRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<MatchUseCase> _logger;

        public MatchUseCase(
            IMatchRepository matchRepository,
            ITeamRepository teamRepository,
            IStadiumRepository stadiumRepository,
            IRefereeRepository refereeRepository,
            ILinesmanRepository linesmanRepository,
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<MatchUseCase> logger)
        {
            _matchRepository = matchRepository;
            _teamRepository = teamRepository;
            _stadiumRepository = stadiumRepository;
            _refereeRepository = refereeRepository;
            _linesmanRepository = linesmanRepository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<MatchInfoDto> CreateMatch(CreateMatchDto createMatchDto)
        {
            var homeTeam = await _teamRepository.FindOneAsync(predicate: t => t.Id == createMatchDto.HomeTeamId) ?? throw new NotFoundException("Home Team");
            var awayTeam = await _teamRepository.FindOneAsync(predicate: t => t.Id == createMatchDto.AwayTeamId) ?? throw new NotFoundException("Away Team");

            var stadium = await _stadiumRepository.FindOneAsync(predicate: t => t.Id == createMatchDto.StadiumId) ?? throw new NotFoundException("Stadium");

            var referee = await _refereeRepository.FindOneAsync(predicate: t => t.Id == createMatchDto.RefereeId) ?? throw new NotFoundException("Referee");
            var linesman1 = await _linesmanRepository.FindOneAsync(predicate: t => t.Id == createMatchDto.Linesman1Id) ?? throw new NotFoundException("Linesman 1");
            var linesman2 = await _linesmanRepository.FindOneAsync(predicate: t => t.Id == createMatchDto.Linesman2Id) ?? throw new NotFoundException("Linesman 2");

            Match match = _mapper.Map<Match>(createMatchDto);
            await _matchRepository.AddAsync(match);
            await _unitOfWork.SaveChangesAsync();

            match.HomeTeam = homeTeam;
            match.AwayTeam = awayTeam;
            match.Referee = referee;
            match.Linesman1 = linesman1;
            match.Linesman2 = linesman2;
            match.Stadium = stadium;

            return _mapper.Map<MatchInfoDto>(match);
        }
        public async Task<MatchInfoDto> UpdateMatch(Guid matchId, CreateMatchDto createMatchDto)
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
        public async Task<PaginatedResultDto<MatchInfoDto>> GetMatch(GetMatchFilterDto filter)
        {
            Expression<Func<Match, bool>> predicate = m =>
            (string.IsNullOrEmpty(filter.HomeTeam) || m.HomeTeam.Name.ToLower().Contains(filter.HomeTeam.ToLower())) &&
            (string.IsNullOrEmpty(filter.AwayTeam) || m.AwayTeam.Name.ToLower().Contains(filter.AwayTeam.ToLower())) &&
            (string.IsNullOrEmpty(filter.Stadium) || m.Stadium.Name.ToLower().Contains(filter.Stadium.ToLower())) &&
            (string.IsNullOrEmpty(filter.Referee) || m.Referee.Name.ToLower().Contains(filter.Referee.ToLower())) &&
            (string.IsNullOrEmpty(filter.Linesman1) || m.Linesman1.Name.ToLower().Contains(filter.Linesman1.ToLower())) &&
            (string.IsNullOrEmpty(filter.Linesman2) || m.Linesman2.Name.ToLower().Contains(filter.Linesman2.ToLower()));

            Expression<Func<Match, object>>[] includes =
            {
                m=>m.HomeTeam,
                m=>m.HomeTeam.Stadium,
                m=>m.AwayTeam,
                m=>m.AwayTeam.Stadium,
                m=>m.Stadium,
                m=>m.Referee,
                m=>m.Linesman1,
                m=>m.Linesman2
            };

            var matches = await _matchRepository.GetAllAsync(
                predicate: predicate,
                page: filter.Page,
                count: filter.PageSize,
                includes: includes,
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
        public async Task<MatchInfoDto> GetMatch(Guid matchId)
        {
            Expression<Func<Match, object>>[] includes =
           {
                m=>m.HomeTeam,
                m=>m.HomeTeam.Stadium,
                m=>m.AwayTeam,
                m=>m.AwayTeam.Stadium,
                m=>m.Stadium,
                m=>m.Referee,
                m=>m.Linesman1,
                m=>m.Linesman2
            };

            var matches = await _matchRepository.GetAllAsync(
                predicate: m => m.Id == matchId,
                includes: includes);

            var match = matches.FirstOrDefault();
            if (match == null)
                throw new NotFoundException("Match");
            return _mapper.Map<MatchInfoDto>(match);
        }
        public async Task DeleteMatch(Guid matchId)
        {
            var match = await _matchRepository.FindOneAsync(m => m.Id == matchId, tracking: true) ?? throw new NotFoundException("Match");
            _matchRepository.DeleteAsync(match);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
