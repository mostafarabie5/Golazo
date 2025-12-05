namespace Golazo.Backend.Application.Interfaces
{
    public interface IEmailService
    {
        Task SendVerificationEmail(string toEmail, string emailBody);
    }
}
