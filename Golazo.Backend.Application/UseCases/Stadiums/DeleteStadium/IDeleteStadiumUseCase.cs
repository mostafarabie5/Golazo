using Golazo.Backend.Application.Dtos;

namespace Golazo.Backend.Application.UseCases.Stadiums.DeleteStadium
{
    public interface IDeleteStadiumUseCase
    {
        Task ExecuteAsync(Guid stadiumId);
    }
}
