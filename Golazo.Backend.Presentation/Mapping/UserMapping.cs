using AutoMapper;
using Golazo.Backend.Application.Dtos;
using Golazo.Backend.Presentation.ViewModels;
using Golazo.Backend.Application.UseCases.Users.UpdateUserInfo;

namespace Golazo.Backend.Presentation.Mapping
{
    public class UserMapping : Profile
    {
        public UserMapping()
        {
            #region VMs --> Dtos
            CreateMap<UpdateUserInfoVm, UpdateUserInfoDto>();
            #endregion
        }
    }
}
