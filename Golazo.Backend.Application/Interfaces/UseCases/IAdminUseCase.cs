using Golazo.Backend.Application.Dtos;

namespace Golazo.Backend.Application.Interfaces
{
    public interface IAdminUseCase
    {
        Task<PaginatedResultDto<UserInfoDto>> GetUnconfirmedAccount(UnconfirmedAccountFilterDto filter);
        Task ConfirmAccount(Guid userId);
        Task DeleteUser(Guid userId);
        Task<PaginatedResultDto<UserInfoDto>> GetUsers(UserFilterDto filter);
    }
}
