using Golazo.Backend.Application.Dtos;

namespace Golazo.Backend.Application.UseCases.Auth.RegisterManager
{
    public interface IRegisterManagerUseCase
    {
        Task<SignUpDto> ExecuteAsync(SignUpDto signUpDto);
    }
}
