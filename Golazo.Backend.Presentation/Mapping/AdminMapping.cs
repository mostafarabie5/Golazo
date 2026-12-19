using AutoMapper;
using Golazo.Backend.Application.Dtos;
using Golazo.Backend.Presentation.ViewModels;
using Golazo.Backend.Application.UseCases.Admin.GetUnconfirmedAccounts;
using Golazo.Backend.Application.UseCases.Admin.GetUsers;

namespace Golazo.Backend.Presentation.Mapping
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
