using Golazo.Backend.Application.Dtos;

namespace Golazo.Backend.Application.UseCases.Auth.LoginUser
{
    public interface ILoginUserUseCase
    {
        Task<SuccessfulLoginUserDto> ExecuteAsync(LoginUserDto loginUserDto);
    }
}
