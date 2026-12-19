namespace Golazo.Backend.Application.Interfaces.UseCases.Matches
{
    public interface IDeleteMatchUseCase
    {
        Task ExecuteAsync(Guid matchId);
    }
}
