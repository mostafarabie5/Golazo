using Golazo.Backend.Application.Exceptions;
using Golazo.Backend.Application.Interfaces.UseCases.Matches;
using Golazo.Backend.Domain.Interfaces;

namespace Golazo.Backend.Application.UseCases.Matches
{
    public class DeleteMatchUseCase : IDeleteMatchUseCase
    {
        private readonly IMatchRepository _matchRepository;
        private readonly IUnitOfWork _unitOfWork;

        public DeleteMatchUseCase(IMatchRepository matchRepository, IUnitOfWork unitOfWork)
        {
            _matchRepository = matchRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task ExecuteAsync(Guid matchId)
        {
            var match = await _matchRepository.FindOneAsync(m => m.Id == matchId, tracking: true) ?? throw new NotFoundException("Match");
            _matchRepository.DeleteAsync(match);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
