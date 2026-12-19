using Golazo.Backend.Application.Dtos;

namespace Golazo.Backend.Application.UseCases.Admin.GetUnconfirmedAccounts
{
    public interface IGetUnconfirmedAccountsUseCase
    {
        Task<PaginatedResultDto<UserInfoDto>> ExecuteAsync(UnconfirmedAccountFilterDto filter);
    }
}
