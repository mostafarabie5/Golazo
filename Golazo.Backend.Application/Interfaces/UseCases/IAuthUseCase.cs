using Golazo.Backend.Application.Dtos;

namespace Golazo.Backend.Application.Interfaces
{
    public interface IAuthUseCase
    {
        Task<SignUpDto> RegisterFanAsync(SignUpDto signUpDto);
        Task<SignUpDto> RegisterManagerAsync(SignUpDto signUpDto);
        Task<SuccessfulLoginUserDto> LoginUserAsync(LoginUserDto loginUserDto);
        Task<SuccessfulLoginUserDto> ConfirmEmailAsync(ConfirmEmailDto confirmEmailDto);
        Task ResendVerificationEmailAsync(string email);
    }
}
