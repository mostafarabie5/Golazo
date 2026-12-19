using Golazo.Backend.Application.Dtos;

namespace Golazo.Backend.Application.UseCases.Users.GetUserInfo
{
    public interface IGetUserInfoUseCase
    {
        Task<UserInfoDto> ExecuteAsync(Guid userId);
    }
}
