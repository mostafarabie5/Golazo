using BCryptNet = BCrypt.Net.BCrypt;
using Golazo.Backend.Application.Interfaces;
using Golazo.Backend.Domain.Entities;
using Golazo.Backend.Domain.Enums;
using Golazo.Backend.Domain.Interfaces;

namespace Golazo.Backend.Application.Services
{
    public class OtpIssuer : IOtpIssuer
    {
        private readonly IOtpRepository _otpRepository;
        private readonly IUnitOfWork _unitOfWork;

        public OtpIssuer(IOtpRepository otpRepository, IUnitOfWork unitOfWork)
        {
            _otpRepository = otpRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<string> IssueEmailVerificationOtpAsync(int validityMinutes, Guid userId)
        {
            var otp = new Random().Next(100000, 1000000).ToString();
            var otpHash = BCryptNet.HashPassword(otp);

            var otpEntity = new Otp
            {
                Code = otpHash,
                ExpireAt = DateTimeOffset.UtcNow.AddMinutes(validityMinutes),
                UserId = userId,
                Type = OtpType.EmailVerification,
            };

            await _otpRepository.AddAsync(otpEntity);
            await _unitOfWork.SaveChangesAsync();
            return otp;
        }
    }
}
