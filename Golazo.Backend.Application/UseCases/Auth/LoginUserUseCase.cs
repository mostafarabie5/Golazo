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
    public class LoginUserUseCase : ILoginUserUseCase
    {
        private readonly IMapper _mapper;
        private readonly IConfiguration _configuration;
        private readonly IUserRepository _userRepository;
        private readonly IOtpRepository _otpRepository;
        private readonly IEmailService _emailService;
        private readonly IJwtService _jwtService;
        private readonly IOtpIssuer _otpIssuer;

        public LoginUserUseCase(
            IMapper mapper,
            IConfiguration configuration,
            IUserRepository userRepository,
            IOtpRepository otpRepository,
            IEmailService emailService,
            IJwtService jwtService,
            IOtpIssuer otpIssuer)
        {
            _mapper = mapper;
            _configuration = configuration;
            _userRepository = userRepository;
            _otpRepository = otpRepository;
            _emailService = emailService;
            _jwtService = jwtService;
            _otpIssuer = otpIssuer;
        }

        public async Task<SuccessfulLoginUserDto> ExecuteAsync(LoginUserDto loginUserDto)
        {
            User? user = null;
            if (loginUserDto.Email != null)
                user = await _userRepository.FindByEmailAsync(loginUserDto.Email);
            else if (loginUserDto.UserName != null)
                user = await _userRepository.FindByNameAsync(loginUserDto.UserName);

            if (user == null)
            {
                throw new BadHttpRequestException("Email or username or password are wrong");
            }

            List<string> roles = await _userRepository.GetUserRole(user);

            if (!user.EmailConfirmed)
            {
                if (roles.Contains(UserRoles.Fan.ToString()))
                {
                    var validOtps = await _otpRepository.GetAllAsync(
                        predicate: o => o.UserId == user.Id && o.IsValid && o.Type == OtpType.EmailVerification,
                        tracking: true,
                        orderBy: p => p.ExpireAt,
                        descending: true);

                    var otp = validOtps.FirstOrDefault();
                    if (otp == null || otp.ExpireAt <= DateTimeOffset.UtcNow)
                    {
                        var validityMinutes = int.Parse(_configuration["OtpSettings:EmailVerificationValidityMinutes"] ?? "10");
                        var newOtpValue = await _otpIssuer.IssueEmailVerificationOtpAsync(validityMinutes, user.Id);
                        string emailBody = EmailTemplates.GetRegistrationEmail(newOtpValue, validityMinutes, DateTimeOffset.UtcNow.Year, "");
                        await _emailService.SendVerificationEmail(user.Email!, emailBody);
                    }
                    throw new BadHttpRequestException("The email is not verified.Please check Your email");
                }
                else if (roles.Contains(UserRoles.Manager.ToString()))
                {
                    throw new BadHttpRequestException("Please wait until Admin Approval");
                }
            }

            bool isPasswordValid = await _userRepository.CheckUserPassword(user, loginUserDto.Password);

            if (!isPasswordValid)
            {
                throw new BadHttpRequestException("Email or username or password are wrong");
            }

            var result = _mapper.Map<SuccessfulLoginUserDto>(user);

            result.Roles = roles.Select(role => Enum.Parse<UserRoles>(role)).ToList();

            string token = _jwtService.GenerateAuthToken(user);
            result.Token = token;
            return result;
        }
    }
}
