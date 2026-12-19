using Golazo.Backend.Application.Dtos;

namespace Golazo.Backend.Application.Interfaces.UseCases.Auth
{
    public interface IConfirmEmailUseCase
    {
        Task<SuccessfulLoginUserDto> ExecuteAsync(ConfirmEmailDto confirmEmailDto);
    }
}
