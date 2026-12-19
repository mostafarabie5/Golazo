using AutoMapper;
using Golazo.Backend.Application.Dtos;
using Golazo.Backend.Application.Exceptions;
using Golazo.Backend.Application.Interfaces.UseCases.Users;
using Golazo.Backend.Domain.Enums;
using Golazo.Backend.Domain.Interfaces;

namespace Golazo.Backend.Application.UseCases.Users
{
    public class GetUserInfoUseCase : IGetUserInfoUseCase
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;

        public GetUserInfoUseCase(IUserRepository userRepository, IMapper mapper)
        {
            _userRepository = userRepository;
            _mapper = mapper;
        }

        public async Task<UserInfoDto> ExecuteAsync(Guid userId)
        {
            var user = await _userRepository.FindByIdAsync(userId) ?? throw new NotFoundException("User");
            var roles = await _userRepository.GetUserRole(user);
            var resultDto = _mapper.Map<UserInfoDto>(user);

            resultDto.Roles = roles.Select(role => Enum.Parse<UserRoles>(role)).ToList();
            return resultDto;
        }
    }
}
