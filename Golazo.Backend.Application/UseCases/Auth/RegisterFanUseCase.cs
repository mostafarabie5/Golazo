using AutoMapper;
using Golazo.Backend.Application.Dtos;
using Golazo.Backend.Application.Interfaces;
using Golazo.Backend.Application.Interfaces.UseCases.Auth;
using Golazo.Backend.Application.Utils;
using Golazo.Backend.Domain.Entities;
using Golazo.Backend.Domain.Enums;
using Golazo.Backend.Domain.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

namespace Golazo.Backend.Application.UseCases.Auth
{
    public class RegisterFanUseCase : IRegisterFanUseCase
    {
        private readonly IMapper _mapper;
        private readonly IConfiguration _configuration;
        private readonly IUserRepository _userRepository;
        private readonly IEmailService _emailService;
        private readonly IOtpIssuer _otpIssuer;

        public RegisterFanUseCase(
            IMapper mapper,
            IConfiguration configuration,
            IUserRepository userRepository,
            IEmailService emailService,
            IOtpIssuer otpIssuer)
        {
            _mapper = mapper;
            _configuration = configuration;
            _userRepository = userRepository;
            _emailService = emailService;
            _otpIssuer = otpIssuer;
        }

        public async Task<SignUpDto> ExecuteAsync(SignUpDto signUpDto)
        {
            User? user = await _userRepository.FindByEmailAsync(signUpDto.Email);

            if (user != null)
            {
                throw new BadHttpRequestException("The email is already in the system");
            }

            user = _mapper.Map<User>(signUpDto);
            await _userRepository.CreateNewUser(user, signUpDto.Password);

            await _userRepository.AddRolesAsync(user, UserRoles.Fan.ToString());

            var validityMinutes = int.Parse(_configuration["OtpSettings:EmailVerificationValidityMinutes"] ?? "10");
            var otp = await _otpIssuer.IssueEmailVerificationOtpAsync(validityMinutes, user.Id);

            string emailBody = EmailTemplates.GetRegistrationEmail(otp, validityMinutes, DateTimeOffset.UtcNow.Year, "");
            await _emailService.SendVerificationEmail(signUpDto.Email, emailBody);
            return signUpDto;
        }
    }
}
