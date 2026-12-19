using Golazo.Backend.Application.Dtos;

namespace Golazo.Backend.Application.Interfaces.UseCases.Stadiums
{
    public interface IDeleteStadiumUseCase
    {
        Task ExecuteAsync(Guid stadiumId);
    }
}
