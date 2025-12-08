using Golazo.Backend.Application.Dtos;

namespace Golazo.Backend.Application.Interfaces
{
    public interface ILinesmanUseCase
    {
        Task<LinesmanInfoDto> CreateLinesman(CreateLinesmanDto createlinesmanDto);
        Task<PaginatedResultDto<LinesmanInfoDto>> GetLinesman(GetLinesmanFilterDto filter);
        Task<LinesmanInfoDto> GetLinesman(Guid linesmanId);
        Task DeleteLinesman(Guid linesmanId);
    }
}
