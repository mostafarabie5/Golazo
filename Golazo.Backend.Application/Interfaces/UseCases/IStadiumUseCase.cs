using Golazo.Backend.Application.Dtos;
using Golazo.Backend.Application.Dtos.Stadium;

namespace Golazo.Backend.Application.Interfaces
{
    public interface IStadiumUseCase
    {
        Task<StadiumInfoDto> CreateStadiumAsync(CreateStadiumDto createStadiumDto);
        Task<PaginatedResultDto<StadiumInfoDto>> GetStadiums(GetStadiumFilterDto filter);
        Task<StadiumInfoDto> GetStadium(Guid stadiumId);
        Task DeleteStadium(Guid stadiumId);
    }
}
