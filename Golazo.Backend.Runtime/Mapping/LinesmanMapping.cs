using AutoMapper;
using Golazo.Backend.Application.Dtos;
using Golazo.Backend.Domain.Entities;
using Golazo.Backend.Presentation.Responses;
using Golazo.Backend.Presentation.ViewModels;

namespace Golazo.Backend.Runtime.Mapping
{
    public class LinesmanMapping : Profile
    {
        public LinesmanMapping()
        {
            #region VMs --> Dtos
            CreateMap<CreateLinesmanVm, CreateLinesmanDto>();
            CreateMap<GetLinesmanFilterVm, GetLinesmanFilterDto>();
            #endregion

            #region Dtos --> Entities
            CreateMap<CreateLinesmanDto, Linesman>();
            #endregion

            #region Entities --> Dtos
            CreateMap<Linesman, LinesmanInfoDto>();
            #endregion

            #region Dtos --> Responses
            CreateMap<LinesmanInfoDto, LinesmanInfoResponse>();
            CreateMap<PaginatedResultDto<LinesmanInfoDto>, PaginatedResultResponse<LinesmanInfoResponse>>();
            #endregion
        }
    }
}
