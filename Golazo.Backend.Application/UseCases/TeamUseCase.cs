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
    public class TeamUseCase : ITeamUseCase
    {
        private readonly ITeamRepository _teamRepository;
        private readonly IStadiumRepository _stadiumRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<TeamUseCase> _logger;

        public TeamUseCase(ITeamRepository teamRepository, IStadiumRepository stadiumRepository, IUnitOfWork unitOfWork, IMapper mapper, ILogger<TeamUseCase> logger)
        {
            _logger = logger;
            _teamRepository = teamRepository;
            _stadiumRepository = stadiumRepository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<TeamInfoDto> CreateTeam(CreateTeamDto createTeamDto)
        {
            var stadium = await _stadiumRepository.FindOneAsync(predicate: s => s.Id == createTeamDto.StadiumId) ?? throw new NotFoundException("Stadium");

            Team team = _mapper.Map<Team>(createTeamDto);
            await _teamRepository.AddAsync(team);
            await _unitOfWork.SaveChangesAsync();

            team.Stadium = stadium;
            return _mapper.Map<TeamInfoDto>(team);
        }
        public async Task<PaginatedResultDto<TeamInfoDto>> GetTeam(GetTeamFilterDto filter)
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
        public async Task<TeamInfoDto> GetTeam(Guid teamId)
        {
            Expression<Func<Team, bool>> predicate = t => t.Id == teamId;

            var teams = await _teamRepository.GetAllAsync(
                predicate: predicate,
                includes: t => t.Stadium);

            var team = teams.FirstOrDefault();
            if (team == null)
                throw new NotFoundException("Team");
            return _mapper.Map<TeamInfoDto>(team);
        }
        public async Task DeleteTeam(Guid teamId)
        {
            var team = await _teamRepository.FindOneAsync(t => t.Id == teamId) ?? throw new NotFoundException("Team");
            _logger.LogInformation("Deleting team: {TeamName} with ID: {TeamId}", team.Name, team.Id);
            _teamRepository.DeleteAsync(team);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
