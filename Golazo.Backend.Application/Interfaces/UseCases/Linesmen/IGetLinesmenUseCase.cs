using Golazo.Backend.Application.Dtos;

namespace Golazo.Backend.Application.Interfaces.UseCases.Linesmen
{
    public interface IGetLinesmenUseCase
    {
        Task<PaginatedResultDto<LinesmanInfoDto>> ExecuteAsync(GetLinesmanFilterDto filter);
    }
}
