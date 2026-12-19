using Golazo.Backend.Application.Dtos;

namespace Golazo.Backend.Application.Interfaces.UseCases.Admin
{
    public interface IGetUnconfirmedAccountsUseCase
    {
        Task<PaginatedResultDto<UserInfoDto>> ExecuteAsync(UnconfirmedAccountFilterDto filter);
    }
}
