using Golazo.Backend.Application.Dtos;
using Golazo.Backend.Application.Dtos.Auth;

namespace Golazo.Backend.Application.Interfaces
{
    public interface IAuthUseCase
    {
        Task<SignUpDto> RegisterFanAsync(SignUpDto signUpDto);
        Task<SuccessfulLoginUserDto> LoginUser(LoginUserDto loginUserDto);
    }
}
