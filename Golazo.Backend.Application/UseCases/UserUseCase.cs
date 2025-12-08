using AutoMapper;
using Golazo.Backend.Application.Dtos;
using Golazo.Backend.Application.Exceptions;
using Golazo.Backend.Application.Interfaces;
using Golazo.Backend.Domain.Enums;
using Golazo.Backend.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace Golazo.Backend.Application.UseCases
{
    public class UserUseCase : IUserUseCase
    {
        private readonly IUserRepository _userRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<UserUseCase> _logger;

        public UserUseCase(IUserRepository userRepository, IUnitOfWork unitOfWork, IMapper mapper, ILogger<UserUseCase> logger)
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
            _userRepository = userRepository;
            _mapper = mapper;
        }

        public async Task<UserInfoDto> UpdateUserInfo(Guid userId, UpdateUserInfoDto updateUserInfoDto)
        {
            var user = await _userRepository.FindOneAsync(predicate: u => u.Id == userId, tracking: true) ?? throw new NotFoundException("User");

            user.FirstName = updateUserInfoDto.FirstName;
            user.LastName = updateUserInfoDto.LastName;
            user.BirthDate = updateUserInfoDto.BirthDate;
            user.Gender = updateUserInfoDto.Gender;
            user.City = updateUserInfoDto.City;
            user.Address = updateUserInfoDto.Address;

            await _unitOfWork.SaveChangesAsync();
            return _mapper.Map<UserInfoDto>(user);
        }
        public async Task<UserInfoDto> GetUserInfo(Guid userId)
        {
            var user = await _userRepository.FindByIdAsync(userId) ?? throw new NotFoundException("User");
            var roles = await _userRepository.GetUserRole(user);
            var resultDto = _mapper.Map<UserInfoDto>(user);

            resultDto.Roles = roles.Select(role => Enum.Parse<UserRoles>(role)).ToList();
            return resultDto;
        }
    }
}
