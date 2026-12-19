using Golazo.Backend.Application.Exceptions;
using Golazo.Backend.Application.Interfaces.UseCases.Linesmen;
using Golazo.Backend.Domain.Interfaces;

namespace Golazo.Backend.Application.UseCases.Linesmen
{
    public class DeleteLinesmanUseCase : IDeleteLinesmanUseCase
    {
        private readonly ILinesmanRepository _linesmanRepository;
        private readonly IUnitOfWork _unitOfWork;

        public DeleteLinesmanUseCase(ILinesmanRepository linesmanRepository, IUnitOfWork unitOfWork)
        {
            _linesmanRepository = linesmanRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task ExecuteAsync(Guid linesmanId)
        {
            var linesman = await _linesmanRepository.FindOneAsync(predicate: r => r.Id == linesmanId, tracking: true);
            if (linesman == null)
            {
                throw new NotFoundException("Referee");
            }
            _linesmanRepository.DeleteAsync(linesman);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
