using Golazo.Backend.Application.Dtos;

namespace Golazo.Backend.Application.Interfaces
{
    public interface IUserUseCase
    {
        Task<UserInfoDto> UpdateUserInfo(Guid userId, UpdateUserInfoDto updateUserInfoDto);
        Task<UserInfoDto> GetUserInfo(Guid userId);
    }
}
