using Golazo.Backend.Application.Dtos;

namespace Golazo.Backend.Application.UseCases.Auth.ConfirmEmail
{
    public interface IConfirmEmailUseCase
    {
        Task<SuccessfulLoginUserDto> ExecuteAsync(ConfirmEmailDto confirmEmailDto);
    }
}
