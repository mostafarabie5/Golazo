using AutoMapper;
using Golazo.Backend.Application.Dtos;
using Golazo.Backend.Domain.Entities;
using Golazo.Backend.Presentation.Responses;
using Golazo.Backend.Presentation.ViewModels;
using Golazo.Backend.Application.UseCases.Reservations.CreateReservation;
using Golazo.Backend.Application.UseCases.Reservations.GetReservations;

namespace Golazo.Backend.Presentation.Mapping
{
    public class ReservationMapping : Profile
    {
        public ReservationMapping()
        {
            CreateMap<CreateReservationVm, CreateReservationDto>();
            CreateMap<ReservationFilterVm, ReservationFilterDto>();
            CreateMap<CreateReservationDto, Reservation>();

            CreateMap<Reservation, ReservationInfoDto>()
                .ForMember(d => d.User, o => o.Ignore());
            CreateMap<ReservationInfoDto, ReservationInfoResponse>();
            CreateMap<PaginatedResultDto<ReservationInfoDto>, PaginatedResultResponse<ReservationInfoResponse>>();
        }
    }
}
