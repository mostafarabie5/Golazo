using Golazo.Backend.Application.Dtos;
using Golazo.Backend.Application.Dtos;

namespace Golazo.Backend.Application.Interfaces
{
    public interface IAuthUseCase
    {
        Task<SignUpDto> RegisterFanAsync(SignUpDto signUpDto);
        Task<SuccessfulLoginUserDto> LoginUser(LoginUserDto loginUserDto);
    }
}
