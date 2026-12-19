using AutoMapper;
using Golazo.Backend.Application.Dtos;
using Golazo.Backend.Domain.Entities;
using Golazo.Backend.Presentation.Responses;
using Golazo.Backend.Presentation.ViewModels;
using Golazo.Backend.Application.UseCases.Referees.CreateReferee;
using Golazo.Backend.Application.UseCases.Referees.GetReferees;

namespace Golazo.Backend.Presentation.Mapping
{
    public class RefereeMapping : Profile
    {
        public RefereeMapping()
        {
            #region VMs --> Dtos
            CreateMap<CreateRefereeVm, CreateRefereeDto>();
            CreateMap<GetRefereeFilterVm, GetRefereeFilterDto>();
            #endregion

            #region Dtos --> Entities
            CreateMap<CreateRefereeDto, Referee>();
            #endregion

            #region Entities --> Dtos
            CreateMap<Referee, RefereeInfoDto>();
            #endregion

            #region Dtos --> Responses
            CreateMap<RefereeInfoDto, RefereeInfoResponse>();
            CreateMap<PaginatedResultDto<RefereeInfoDto>, PaginatedResultResponse<RefereeInfoResponse>>();
            #endregion
        }
    }
}
