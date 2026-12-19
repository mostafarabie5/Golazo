using BCryptNet = BCrypt.Net.BCrypt;
using AutoMapper;
using Golazo.Backend.Application.Dtos;
using Golazo.Backend.Application.Exceptions;
using Golazo.Backend.Application.Interfaces;
using Golazo.Backend.Application.Interfaces.UseCases.Auth;
using Golazo.Backend.Domain.Enums;
using Golazo.Backend.Domain.Interfaces;
using Microsoft.AspNetCore.Http;

namespace Golazo.Backend.Application.UseCases.Auth
{
    public class ConfirmEmailUseCase : IConfirmEmailUseCase
    {
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserRepository _userRepository;
        private readonly IOtpRepository _otpRepository;
        private readonly IJwtService _jwtService;

        public ConfirmEmailUseCase(
            IMapper mapper,
            IUnitOfWork unitOfWork,
            IUserRepository userRepository,
            IOtpRepository otpRepository,
            IJwtService jwtService)
        {
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _userRepository = userRepository;
            _otpRepository = otpRepository;
            _jwtService = jwtService;
        }

        public async Task<SuccessfulLoginUserDto> ExecuteAsync(ConfirmEmailDto confirmEmailDto)
        {
            var user = await _userRepository.FindByEmailAsync(confirmEmailDto.Email);
            if (user == null)
            {
                throw new NotFoundException("User");
            }

            var otps = await _otpRepository.GetAllAsync(
                predicate: o => o.UserId == user.Id && o.IsValid && o.Type == OtpType.EmailVerification,
                tracking: true,
                orderBy: o => o.ExpireAt,
                descending: true);

            var otp = otps.FirstOrDefault();

            if (otp != null)
            {
                foreach (var invalidOtp in otps.Where(o => o.Id != otp.Id))
                    invalidOtp.IsValid = false;
                await _unitOfWork.SaveChangesAsync();
            }

            if (otp == null || !BCryptNet.Verify(confirmEmailDto.Otp, otp.Code))
            {
                throw new BadHttpRequestException("Otp is invalid or expired");
            }

            user.EmailConfirmed = true;

            otp.IsValid = false;

            _userRepository.Update(user);
            await _unitOfWork.SaveChangesAsync();

            var resultDto = _mapper.Map<SuccessfulLoginUserDto>(user);

            string token = _jwtService.GenerateAuthToken(user);
            resultDto.Token = token;

            List<string> roles = await _userRepository.GetUserRole(user);
            resultDto.Roles = roles.Select(role => Enum.Parse<UserRoles>(role)).ToList();

            return resultDto;
        }
    }
}
