using AutoMapper;
using Golazo.Backend.Application.Dtos;
using Golazo.Backend.Domain.Entities;
using Golazo.Backend.Presentation.ViewModels;
using Golazo.Backend.Presentation.Responses;
using Golazo.Backend.Application.UseCases.Teams.GetTeams;
using Golazo.Backend.Application.UseCases.Teams.CreateTeam;

namespace Golazo.Backend.Presentation.Mapping
{
    public class TeamMapping : Profile
    {
        public TeamMapping()
        {
            #region Vms --> Dto
            CreateMap<CreateTeamVm, CreateTeamDto>();
            CreateMap<GetTeamFilterVm, GetTeamFilterDto>();
            #endregion

            #region Dtos --> Entities
            CreateMap<CreateTeamDto, Team>();
            #endregion

            #region Entities --> Dtos
            CreateMap<Team, TeamInfoDto>();
            #endregion

            #region Dtos --> Responses
            CreateMap<TeamInfoDto, TeamInfoResponse>();
            CreateMap<PaginatedResultDto<TeamInfoDto>, PaginatedResultResponse<TeamInfoResponse>>();
            #endregion
        }
    }
}
