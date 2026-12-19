using Golazo.Backend.Application.Dtos;

namespace Golazo.Backend.Application.Interfaces.UseCases.Auth
{
    public interface IRegisterFanUseCase
    {
        Task<SignUpDto> ExecuteAsync(SignUpDto signUpDto);
    }
}
