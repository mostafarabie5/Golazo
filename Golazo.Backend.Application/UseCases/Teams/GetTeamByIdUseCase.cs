using AutoMapper;
using Golazo.Backend.Application.Dtos;
using Golazo.Backend.Application.Exceptions;
using Golazo.Backend.Application.Interfaces.UseCases.Teams;
using Golazo.Backend.Domain.Entities;
using Golazo.Backend.Domain.Interfaces;
using System.Linq.Expressions;

namespace Golazo.Backend.Application.UseCases.Teams
{
    public class GetTeamByIdUseCase : IGetTeamByIdUseCase
    {
        private readonly ITeamRepository _teamRepository;
        private readonly IMapper _mapper;

        public GetTeamByIdUseCase(ITeamRepository teamRepository, IMapper mapper)
        {
            _teamRepository = teamRepository;
            _mapper = mapper;
        }

        public async Task<TeamInfoDto> ExecuteAsync(Guid teamId)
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
    }
}
