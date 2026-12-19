using Golazo.Backend.Application.Dtos;

namespace Golazo.Backend.Application.UseCases.Users.UpdateUserInfo
{
    public interface IUpdateUserInfoUseCase
    {
        Task<UserInfoDto> ExecuteAsync(Guid userId, UpdateUserInfoDto updateUserInfoDto);
    }
}
