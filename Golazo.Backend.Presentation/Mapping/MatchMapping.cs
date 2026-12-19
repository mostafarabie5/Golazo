using AutoMapper;
using Golazo.Backend.Application.Dtos;
using Golazo.Backend.Domain.Entities;
using Golazo.Backend.Presentation.ViewModels;
using Golazo.Backend.Presentation.Responses;
using Golazo.Backend.Application.UseCases.Matches.GetMatches;

namespace Golazo.Backend.Presentation.Mapping
{
    public class MatchMapping : Profile
    {
        public MatchMapping()
        {
            #region Vms --> Dtos
            CreateMap<CreateMatchVm, CreateMatchDto>();
            CreateMap<GetMatchFilterVm, GetMatchFilterDto>();
            #endregion

            #region Dtos --> Entities
            CreateMap<CreateMatchDto, Match>();
            #endregion

            #region Entities --> Dtos
            CreateMap<Match, MatchInfoDto>();
            #endregion

            #region Dtos --> Responses
            CreateMap<MatchInfoDto, MatchInfoResponse>();
            CreateMap<PaginatedResultDto<MatchInfoDto>, PaginatedResultResponse<MatchInfoResponse>>();
            #endregion
        }
    }
}
