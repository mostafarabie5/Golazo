using Golazo.Backend.Application.Exceptions;
using Golazo.Backend.Application.Interfaces.UseCases.Stadiums;
using Golazo.Backend.Domain.Entities;
using Golazo.Backend.Domain.Interfaces;

namespace Golazo.Backend.Application.UseCases.Stadiums
{
    public class DeleteStadiumUseCase : IDeleteStadiumUseCase
    {
        private readonly IStadiumRepository _stadiumRepository;
        private readonly IUnitOfWork _unitOfWork;

        public DeleteStadiumUseCase(IStadiumRepository stadiumRepository, IUnitOfWork unitOfWork)
        {
            _stadiumRepository = stadiumRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task ExecuteAsync(Guid stadiumId)
        {
            Stadium stadium = await _stadiumRepository.FindOneAsync(s => s.Id == stadiumId) ?? throw new NotFoundException("Stadium");
            _stadiumRepository.DeleteAsync(stadium);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
