using Golazo.Backend.Application.Dtos;

namespace Golazo.Backend.Application.Interfaces.UseCases.Admin
{
    public interface IGetUsersUseCase
    {
        Task<PaginatedResultDto<UserInfoDto>> ExecuteAsync(UserFilterDto filter);
    }
}
