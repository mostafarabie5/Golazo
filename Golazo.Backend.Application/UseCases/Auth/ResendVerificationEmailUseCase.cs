using Golazo.Backend.Application.Exceptions;
using Golazo.Backend.Application.Interfaces;
using Golazo.Backend.Application.Interfaces.UseCases.Auth;
using Golazo.Backend.Application.Utils;
using Golazo.Backend.Domain.Enums;
using Golazo.Backend.Domain.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

namespace Golazo.Backend.Application.UseCases.Auth
{
    public class ResendVerificationEmailUseCase : IResendVerificationEmailUseCase
    {
        private readonly IConfiguration _configuration;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserRepository _userRepository;
        private readonly IOtpRepository _otpRepository;
        private readonly IEmailService _emailService;
        private readonly IOtpIssuer _otpIssuer;

        public ResendVerificationEmailUseCase(
            IConfiguration configuration,
            IUnitOfWork unitOfWork,
            IUserRepository userRepository,
            IOtpRepository otpRepository,
            IEmailService emailService,
            IOtpIssuer otpIssuer)
        {
            _configuration = configuration;
            _unitOfWork = unitOfWork;
            _userRepository = userRepository;
            _otpRepository = otpRepository;
            _emailService = emailService;
            _otpIssuer = otpIssuer;
        }

        public async Task ExecuteAsync(string email)
        {
            var user = await _userRepository.FindByEmailAsync(email);
            if (user == null)
            {
                throw new NotFoundException("User");
            }

            var otps = await _otpRepository.GetAllAsync(
                predicate: o => o.UserId == user.Id && o.IsValid && o.Type == OtpType.EmailVerification,
                tracking: true,
                orderBy: o => o.ExpireAt,
                descending: true);

            var lastOtp = otps.FirstOrDefault();
            int resendVerificationOtpMinutes = _configuration.GetValue<int>("OtpSettings:EmailVerificationResendMinutes");

            if (lastOtp != null && lastOtp.ExpireAt > DateTimeOffset.UtcNow && lastOtp.CreatedAt.AddMinutes(resendVerificationOtpMinutes) > DateTimeOffset.UtcNow)
            {
                throw new BadHttpRequestException($"You must wait {resendVerificationOtpMinutes} minutes before requesting a new verification code.");
            }

            foreach (var otp in otps)
                otp.IsValid = false;

            var validityMinutes = int.Parse(_configuration["OtpSettings:EmailVerificationValidityMinutes"] ?? "10");
            var newOtpValue = await _otpIssuer.IssueEmailVerificationOtpAsync(validityMinutes, user.Id);
            string emailBody = EmailTemplates.GetRegistrationEmail(newOtpValue, validityMinutes, DateTimeOffset.UtcNow.Year, "");
            await _emailService.SendVerificationEmail(user.Email!, emailBody);

            await _unitOfWork.SaveChangesAsync();
        }
    }
}
