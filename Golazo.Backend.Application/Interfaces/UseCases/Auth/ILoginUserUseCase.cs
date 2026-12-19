using Golazo.Backend.Application.Dtos;

namespace Golazo.Backend.Application.Interfaces.UseCases.Auth
{
    public interface ILoginUserUseCase
    {
        Task<SuccessfulLoginUserDto> ExecuteAsync(LoginUserDto loginUserDto);
    }
}
