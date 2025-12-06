using AutoMapper;
using Golazo.Backend.Application.Dtos;
using Golazo.Backend.Presentation.ViewModels;

namespace Golazo.Backend.Runtime.Mapping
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
