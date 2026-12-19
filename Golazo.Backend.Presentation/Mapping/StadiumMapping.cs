using AutoMapper;
using Golazo.Backend.Application.Dtos;
using Golazo.Backend.Domain.Entities;
using Golazo.Backend.Presentation.Responses;
using Golazo.Backend.Presentation.ViewModels;
using Golazo.Backend.Application.UseCases.Stadiums.CreateStadium;
using Golazo.Backend.Application.UseCases.Stadiums.GetStadiums;

namespace Golazo.Backend.Presentation.Mapping
{
    public class StadiumMapping : Profile
    {
        public StadiumMapping()
        {
            #region VMs --> Dtos
            CreateMap<CreateStadiumVm, CreateStadiumDto>();
            CreateMap<GetStadiumsFilterVm, GetStadiumFilterDto>();
            #endregion

            #region Dtos --> Entities
            CreateMap<CreateStadiumDto, Stadium>();
            #endregion

            #region Entities --> Dtos
            CreateMap<Stadium, StadiumInfoDto>();
            #endregion

            #region Dtos --> Responses
            CreateMap<StadiumInfoDto, StadiumInfoResponse>();
            CreateMap<PaginatedResultDto<StadiumInfoDto>, PaginatedResultResponse<StadiumInfoResponse>>();
            #endregion
        }
    }
}
