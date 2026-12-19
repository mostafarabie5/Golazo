using AutoMapper;
using Golazo.Backend.Application.Dtos;
using Golazo.Backend.Application.Exceptions;
using Golazo.Backend.Application.Interfaces.UseCases.Users;
using Golazo.Backend.Domain.Interfaces;

namespace Golazo.Backend.Application.UseCases.Users
{
    public class UpdateUserInfoUseCase : IUpdateUserInfoUseCase
    {
        private readonly IUserRepository _userRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public UpdateUserInfoUseCase(IUserRepository userRepository, IUnitOfWork unitOfWork, IMapper mapper)
        {
            _userRepository = userRepository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<UserInfoDto> ExecuteAsync(Guid userId, UpdateUserInfoDto updateUserInfoDto)
        {
            var user = await _userRepository.FindByIdAsync(userId) ?? throw new NotFoundException("User");

            user.FirstName = updateUserInfoDto.FirstName;
            user.LastName = updateUserInfoDto.LastName;
            user.BirthDate = updateUserInfoDto.BirthDate;
            user.Gender = updateUserInfoDto.Gender;
            user.City = updateUserInfoDto.City;
            user.Address = updateUserInfoDto.Address;

            _userRepository.Update(user);
            await _unitOfWork.SaveChangesAsync();
            return _mapper.Map<UserInfoDto>(user);
        }
    }
}
