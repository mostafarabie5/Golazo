using AutoMapper;
using Golazo.Backend.Application.Dtos;
using Golazo.Backend.Presentation.ViewModels;

namespace Golazo.Backend.Runtime.Mapping
{
    public class AdminMapping : Profile
    {
        public AdminMapping()
        {
            #region VM --> Dtos
            CreateMap<UnconfirmedAccountFilterVm, UnconfirmedAccountFilterDto>();
            CreateMap<UserFilterVm, UserFilterDto>();

            #endregion

            #region Dtos --> Entities

            #endregion

            #region Entities --> Dtos

            #endregion

            #region Dtos --> Response

            #endregion
        }
    }
}
