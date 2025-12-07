using AutoMapper;
using Golazo.Backend.Application.Dtos;
using Golazo.Backend.Domain.Entities;
using Golazo.Backend.Presentation.Responses;

namespace Golazo.Backend.Runtime.Mapping
{
    public class SeatMapping : Profile
    {
        public SeatMapping()
        {
            #region VMs --> Dtos
            //CreateMap<CreateSeatVm,CreateSeat>
            #endregion

            #region Dtos --> Entities
            #endregion

            #region Entities --> Dtos
            CreateMap<Seat, SeatInfoDto>();
            CreateMap<Seat, SeatStatusDto>();
            #endregion

            #region Dtos --> Responses
            CreateMap<SeatInfoDto, SeatInfoResponse>();
            #endregion
        }
    }
}
