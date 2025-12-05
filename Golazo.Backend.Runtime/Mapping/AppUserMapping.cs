using AutoMapper;
using Golazo.Backend.Application.Dtos;
using Golazo.Backend.Domain.Entities;
using Golazo.Backend.Presentation.Responses;
using Golazo.Backend.Presentation.ViewModels;

namespace Golazo.Backend.Runtime.Mapping
{
    public class AppUserMapping : Profile
    {
        public AppUserMapping()
        {
            #region VM --> Dtos

            CreateMap<SignUpVM, SignUpDto>();
            CreateMap<LoginUserVM, LoginUserDto>();
            CreateMap<ConfirmEmailVm, ConfirmEmailDto>();

            #endregion

            #region Dtos --> Entities

            CreateMap<SignUpDto, AppUser>();

            #endregion

            #region Entities --> Dtos
            CreateMap<AppUser, SuccessfulLoginUserDto>();
            CreateMap<AppUser, SuccessfulLoginUserDto>();
            #endregion

            #region Dtos --> Response

            CreateMap<SignUpDto, SignUpResponse>();
            CreateMap<SuccessfulLoginUserDto, UserInfoResponse>();

            #endregion
        }
    }
}
