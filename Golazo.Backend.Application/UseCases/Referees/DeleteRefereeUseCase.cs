using Golazo.Backend.Application.Exceptions;
using Golazo.Backend.Application.Interfaces.UseCases.Referees;
using Golazo.Backend.Domain.Interfaces;

namespace Golazo.Backend.Application.UseCases.Referees
{
    public class DeleteRefereeUseCase : IDeleteRefereeUseCase
    {
        private readonly IRefereeRepository _refereeRepository;
        private readonly IUnitOfWork _unitOfWork;

        public DeleteRefereeUseCase(IRefereeRepository refereeRepository, IUnitOfWork unitOfWork)
        {
            _refereeRepository = refereeRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task ExecuteAsync(Guid refereeId)
        {
            var referee = await _refereeRepository.FindOneAsync(predicate: r => r.Id == refereeId, tracking: true);
            if (referee == null)
            {
                throw new NotFoundException("Referee");
            }
            _refereeRepository.DeleteAsync(referee);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
