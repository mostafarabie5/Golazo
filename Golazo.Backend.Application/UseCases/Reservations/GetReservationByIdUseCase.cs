using AutoMapper;
using Golazo.Backend.Application.Dtos;
using Golazo.Backend.Application.Exceptions;
using Golazo.Backend.Application.Interfaces.UseCases.Reservations;
using Golazo.Backend.Domain.Interfaces;

namespace Golazo.Backend.Application.UseCases.Reservations
{
    public class GetReservationByIdUseCase : IGetReservationByIdUseCase
    {
        private readonly IUserRepository _userRepository;
        private readonly IReservationRepository _reservationRepository;
        private readonly IMapper _mapper;

        public GetReservationByIdUseCase(IUserRepository userRepository, IReservationRepository reservationRepository, IMapper mapper)
        {
            _userRepository = userRepository;
            _reservationRepository = reservationRepository;
            _mapper = mapper;
        }

        public async Task<ReservationInfoDto> ExecuteAsync(Guid userId, Guid reservationId)
        {
            var reservation = await _reservationRepository.FindOneAsync(
                predicate: r => r.Id == reservationId && r.UserId == userId,
                includes: ReservationIncludes.Full()) ?? throw new NotFoundException("Reservation");

            var dto = _mapper.Map<ReservationInfoDto>(reservation);
            dto.User = _mapper.Map<UserInfoDto>(await _userRepository.FindByIdAsync(userId) ?? throw new NotFoundException("User"));
            return dto;
        }
    }
}
