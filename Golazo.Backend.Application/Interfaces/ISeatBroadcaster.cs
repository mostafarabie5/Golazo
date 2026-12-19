namespace Golazo.Backend.Application.Interfaces
{
    public interface ISeatBroadcaster
    {
        Task BroadcastSeatsAsync(Guid matchId);
    }
}
