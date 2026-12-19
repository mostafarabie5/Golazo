using Golazo.Backend.Application.Exceptions;
using Golazo.Backend.Application.Interfaces.UseCases.Teams;
using Golazo.Backend.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace Golazo.Backend.Application.UseCases.Teams
{
    public class DeleteTeamUseCase : IDeleteTeamUseCase
    {
        private readonly ITeamRepository _teamRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<DeleteTeamUseCase> _logger;

        public DeleteTeamUseCase(ITeamRepository teamRepository, IUnitOfWork unitOfWork, ILogger<DeleteTeamUseCase> logger)
        {
            _teamRepository = teamRepository;
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task ExecuteAsync(Guid teamId)
        {
            var team = await _teamRepository.FindOneAsync(t => t.Id == teamId) ?? throw new NotFoundException("Team");
            _logger.LogInformation("Deleting team: {TeamName} with ID: {TeamId}", team.Name, team.Id);
            _teamRepository.DeleteAsync(team);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
