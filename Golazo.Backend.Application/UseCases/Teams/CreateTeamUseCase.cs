using AutoMapper;
using Golazo.Backend.Application.Dtos;
using Golazo.Backend.Application.Exceptions;
using Golazo.Backend.Application.Interfaces.UseCases.Teams;
using Golazo.Backend.Domain.Entities;
using Golazo.Backend.Domain.Interfaces;

namespace Golazo.Backend.Application.UseCases.Teams
{
    public class CreateTeamUseCase : ICreateTeamUseCase
    {
        private readonly ITeamRepository _teamRepository;
        private readonly IStadiumRepository _stadiumRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CreateTeamUseCase(ITeamRepository teamRepository, IStadiumRepository stadiumRepository, IUnitOfWork unitOfWork, IMapper mapper)
        {
            _teamRepository = teamRepository;
            _stadiumRepository = stadiumRepository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<TeamInfoDto> ExecuteAsync(CreateTeamDto createTeamDto)
        {
            var stadium = await _stadiumRepository.FindOneAsync(predicate: s => s.Id == createTeamDto.StadiumId) ?? throw new NotFoundException("Stadium");

            Team team = _mapper.Map<Team>(createTeamDto);
            await _teamRepository.AddAsync(team);
            await _unitOfWork.SaveChangesAsync();

            team.Stadium = stadium;
            return _mapper.Map<TeamInfoDto>(team);
        }
    }
}
