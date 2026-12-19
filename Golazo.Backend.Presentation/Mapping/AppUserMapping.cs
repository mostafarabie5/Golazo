using AutoMapper;
using Golazo.Backend.Application.Dtos;
using Golazo.Backend.Domain.Entities;
using Golazo.Backend.Presentation.Responses;
using Golazo.Backend.Presentation.ViewModels;
using Golazo.Backend.Application.UseCases.Auth.ConfirmEmail;
using Golazo.Backend.Application.UseCases.Auth.LoginUser;

namespace Golazo.Backend.Presentation.Mapping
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

            CreateMap<SignUpDto, User>();

            #endregion

            #region Entities --> Dtos
            CreateMap<User, SuccessfulLoginUserDto>();
            CreateMap<User, SuccessfulLoginUserDto>();
            CreateMap<User, UserInfoDto>();
            #endregion

            #region Dtos --> Response

            CreateMap<SignUpDto, SignUpResponse>();
            CreateMap<SuccessfulLoginUserDto, UserInfoResponse>();
            CreateMap<UserInfoDto, UserInfoResponse>();
            CreateMap<PaginatedResultDto<UserInfoDto>, PaginatedResultResponse<UserInfoResponse>>();

            #endregion
        }
    }
}
