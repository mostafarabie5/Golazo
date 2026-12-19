namespace Golazo.Backend.Application.Interfaces
{
    public interface IOtpIssuer
    {
        Task<string> IssueEmailVerificationOtpAsync(int validityMinutes, Guid userId);
    }
}
