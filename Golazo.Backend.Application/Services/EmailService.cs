using Golazo.Backend.Application.Interfaces;
using Golazo.Backend.Application.Utils;
using MailKit.Net.Smtp;
using MimeKit;

namespace Golazo.Backend.Application.Services
{
    public class EmailService : IEmailService
    {
        private readonly string _smtpServer;
        private readonly int _smtpPort;
        private readonly string _smtpUser;
        private readonly string _smtpPass;
        private readonly string _fromEmail;

        public EmailService()
        {
            _smtpServer = Environment.GetEnvironmentVariable("SMTP_SERVER") ?? "smtp.gmail.com";
            _smtpPort = int.TryParse(Environment.GetEnvironmentVariable("SMTP_PORT"), out var port) ? port : 587;
            _smtpUser = Environment.GetEnvironmentVariable("SMTP_USER") ?? throw new ArgumentNullException("email or password is not set");
            _smtpPass = Environment.GetEnvironmentVariable("SMTP_PASS") ?? throw new ArgumentNullException("email or password is not set");
            _fromEmail = Environment.GetEnvironmentVariable("FROM_EMAIL") ?? "";
        }
        private async Task SendEmailAsync(string toEmail, string subject, BodyBuilder bodyBuilder)
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("Golazo", _fromEmail));
            message.To.Add(new MailboxAddress("", toEmail));
            message.Subject = subject;

            message.Body = bodyBuilder.ToMessageBody();

            using var client = new SmtpClient();
            await client.ConnectAsync(_smtpServer, _smtpPort, false);
            await client.AuthenticateAsync(_smtpUser, _smtpPass);
            await client.SendAsync(message);
            await client.DisconnectAsync(true);
        }
        public async Task SendVerificationEmail(string toEmail, string emailBody)
        {
            var subject = "Verify Your New Golazo Account";
            var builder = new BodyBuilder();
            builder.HtmlBody = emailBody;
            await SendEmailAsync(toEmail, subject, builder);
        }
        public async Task SendAdminApprovalEmail(string toEmail, string emailBody)
        {
            var subject = "Account Approval Notification - Golazo Platform (EFA Match Reservation)";
            var builder = new BodyBuilder();
            builder.HtmlBody = emailBody;
            await SendEmailAsync(toEmail, subject, builder);
        }
    }
}
