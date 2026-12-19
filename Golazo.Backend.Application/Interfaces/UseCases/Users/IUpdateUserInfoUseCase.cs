using Golazo.Backend.Application.Dtos;

namespace Golazo.Backend.Application.Interfaces.UseCases.Users
{
    public interface IUpdateUserInfoUseCase
    {
        Task<UserInfoDto> ExecuteAsync(Guid userId, UpdateUserInfoDto updateUserInfoDto);
    }
}
