using Golazo.Backend.Application.Dtos;

namespace Golazo.Backend.Application.Interfaces.UseCases.Users
{
    public interface IGetUserInfoUseCase
    {
        Task<UserInfoDto> ExecuteAsync(Guid userId);
    }
}
