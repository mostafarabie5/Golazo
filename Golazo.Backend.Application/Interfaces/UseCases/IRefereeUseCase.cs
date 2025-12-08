using Golazo.Backend.Application.Dtos;

namespace Golazo.Backend.Application.Interfaces
{
    public interface IRefereeUseCase
    {
        Task<RefereeInfoDto> CreateReferee(CreateRefereeDto createRefereeDto);
        Task<PaginatedResultDto<RefereeInfoDto>> GetReferee(GetRefereeFilterDto filter);
        Task<RefereeInfoDto> GetReferee(Guid refereeId);
        Task DeleteReferee(Guid refereeId);
    }
}
