using AutoMapper;
using Golazo.Backend.Application.Dtos;
using Golazo.Backend.Application.Dtos.Auth;
using Golazo.Backend.Application.Dtos.User;
using Golazo.Backend.Application.Exceptions;
using Golazo.Backend.Application.Interfaces;
using Golazo.Backend.Application.Utils;
using Golazo.Backend.Domain.Entities;
using Golazo.Backend.Domain.Enums;
using Golazo.Backend.Domain.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Org.BouncyCastle.Crypto.Macs;

namespace Golazo.Backend.Application.UseCases
{
    public class AuthUseCase : IAuthUseCase
    {
        private readonly ILogger<AuthUseCase> _logger;
        private readonly IMapper _mapper;
        private readonly IConfiguration _configuration;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserRepository _userRepository;
        private readonly IOtpRepository _otpRepository;
        private readonly IEmailService _emailService;
        private readonly IJwtService _jwtService;

        public AuthUseCase(
            ILogger<AuthUseCase> logger,
            IMapper mapper,
            IConfiguration configuration,
            IUnitOfWork unitOfWork,
            IUserRepository userRepository,
            IOtpRepository otpRepository,
            IEmailService emailService,
            IJwtService jwtService)
        {
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _userRepository = userRepository;
            _otpRepository = otpRepository;
            _logger = logger;
            _emailService = emailService;
            _configuration = configuration;
            _jwtService = jwtService;
        }

        private async Task<string> GenerateOtp(int validityMinutes, Guid userId)
        {
            var otp = new Random().Next(100000, 1000000).ToString();
            var otpHash = BCrypt.Net.BCrypt.HashPassword(otp);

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
        public async Task<SignUpDto> RegisterFanAsync(SignUpDto signUpDto)
        {
            AppUser? user = await _userRepository.FindByEmailAsync(signUpDto.Email);

            if (user != null)
            {

                throw new BadHttpRequestException("The email is already in the system");
            }

            user = _mapper.Map<AppUser>(signUpDto);
            await _userRepository.CreateNewUser(user, signUpDto.Password);

            await _userRepository.AddRolesAsync(user, UserRoles.Fan.ToString());

            var validityMinutes = int.Parse(_configuration["OtpSettings:EmailVerificationValidityMinutes"] ?? "10");
            var otp = await GenerateOtp(validityMinutes, user.Id);

            string emailBody = EmailTemplates.GetRegistrationEmail(otp, validityMinutes, DateTimeOffset.UtcNow.Year, "");
            await _emailService.SendVerificationEmail(signUpDto.Email, emailBody);
            return signUpDto;
        }
        public async Task<SuccessfulLoginUserDto> LoginUser(LoginUserDto loginUserDto)
        {
            AppUser? user = null;
            if (loginUserDto.Email != null)
                user = await _userRepository.FindByEmailAsync(loginUserDto.Email);
            else if (loginUserDto.UserName != null)
                user = await _userRepository.FindByNameAsync(loginUserDto.UserName);

            if (user == null)
            {
                throw new BadHttpRequestException("Email or username or password are wrong");
            }

            if (!user.EmailConfirmed)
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
                    var newOtpValue = await GenerateOtp(validityMinutes, user.Id);
                    string emailBody = EmailTemplates.GetRegistrationEmail(newOtpValue, validityMinutes, DateTimeOffset.UtcNow.Year, "");
                    await _emailService.SendVerificationEmail(user.Email!, emailBody);
                }
                throw new BadHttpRequestException("The email is not verified.Please check Your email");
            }

            bool isPasswordValid = await _userRepository.CheckUserPassword(user, loginUserDto.Password);

            if (!isPasswordValid)
            {
                throw new BadHttpRequestException("Email or username or password are wrong");
            }

            var result = _mapper.Map<SuccessfulLoginUserDto>(user);

            List<string> roles = await _userRepository.GetUserRole(user);
            result.Roles = roles.Select(role => Enum.Parse<UserRoles>(role)).ToList();

            string token = _jwtService.GenerateAuthToken(user);
            result.Token = token;
            return result;
        }
    }
}
