using Golazo.Backend.Application.Dtos;

namespace Golazo.Backend.Application.UseCases.Auth.RegisterFan
{
    public interface IRegisterFanUseCase
    {
        Task<SignUpDto> ExecuteAsync(SignUpDto signUpDto);
    }
}
