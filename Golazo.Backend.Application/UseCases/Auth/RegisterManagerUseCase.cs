using AutoMapper;
using Golazo.Backend.Application.Dtos;
using Golazo.Backend.Application.Interfaces.UseCases.Auth;
using Golazo.Backend.Domain.Entities;
using Golazo.Backend.Domain.Enums;
using Golazo.Backend.Domain.Interfaces;
using Microsoft.AspNetCore.Http;

namespace Golazo.Backend.Application.UseCases.Auth
{
    public class RegisterManagerUseCase : IRegisterManagerUseCase
    {
        private readonly IMapper _mapper;
        private readonly IUserRepository _userRepository;

        public RegisterManagerUseCase(IMapper mapper, IUserRepository userRepository)
        {
            _mapper = mapper;
            _userRepository = userRepository;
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

            await _userRepository.AddRolesAsync(user, UserRoles.Manager.ToString());
            return signUpDto;
        }
    }
}
