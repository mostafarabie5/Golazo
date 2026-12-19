using Golazo.Backend.Application.Dtos;

namespace Golazo.Backend.Application.UseCases.Linesmen.GetLinesmen
{
    public interface IGetLinesmenUseCase
    {
        Task<PaginatedResultDto<LinesmanInfoDto>> ExecuteAsync(GetLinesmanFilterDto filter);
    }
}
