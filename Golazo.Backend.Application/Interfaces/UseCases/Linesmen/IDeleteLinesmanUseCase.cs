using Golazo.Backend.Application.Dtos;

namespace Golazo.Backend.Application.Interfaces.UseCases.Linesmen
{
    public interface IDeleteLinesmanUseCase
    {
        Task ExecuteAsync(Guid linesmanId);
    }
}
