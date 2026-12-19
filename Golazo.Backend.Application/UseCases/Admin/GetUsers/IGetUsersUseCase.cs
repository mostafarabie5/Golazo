using Golazo.Backend.Application.Dtos;

namespace Golazo.Backend.Application.UseCases.Admin.GetUsers
{
    public interface IGetUsersUseCase
    {
        Task<PaginatedResultDto<UserInfoDto>> ExecuteAsync(UserFilterDto filter);
    }
}
