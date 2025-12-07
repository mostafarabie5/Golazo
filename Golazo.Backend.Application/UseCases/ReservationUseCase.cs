using AutoMapper;
using Golazo.Backend.Application.Dtos;
using Golazo.Backend.Application.Exceptions;
using Golazo.Backend.Application.Interfaces;
using Golazo.Backend.Domain.Entities;
using Golazo.Backend.Domain.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
namespace Golazo.Backend.Application.UseCases
{
    public class ReservationUseCase : IReservationUseCase
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly IGetMatchSeatsWebSocketHandler _wsHandler;
        private readonly IMatchRepository _matchRepository;
        private readonly IUserRepository _userRepository;
        private readonly IReservationRepository _reservationRepository;
        private readonly ISeatRepository _seatRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<ReservationUseCase> _logger;

        public ReservationUseCase(
            IServiceProvider serviceProvider,
            IGetMatchSeatsWebSocketHandler wsHandler,
            IMatchRepository matchRepository,
            IUserRepository userRepository,
            IReservationRepository reservationRepository,
            ISeatRepository seatRepository,
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<ReservationUseCase> logger)
        {
            _serviceProvider = serviceProvider;
            _wsHandler = wsHandler;
            _matchRepository = matchRepository;
            _userRepository = userRepository;
            _reservationRepository = reservationRepository;
            _seatRepository = seatRepository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ReservationInfoDto> CreateNewReservaion(CreateReservationDto createReservationDto)
        {
            var user = await _userRepository.FindByIdAsync(createReservationDto.UserId) ?? throw new NotFoundException("User");
            var match = await _matchRepository.GetById(createReservationDto.MatchId) ?? throw new NotFoundException("Match");
            var seat = await _seatRepository.GetById(createReservationDto.SeatId) ?? throw new NotFoundException("Seat");

            if (match.ScheduledDateTime < DateTimeOffset.UtcNow)
                throw new BadHttpRequestException("The Reservation is closed");

            bool isSeatReserved = await _reservationRepository.ExistAsync(predicate: r => r.MatchId == match.Id && r.SeatId == seat.Id);
            if (isSeatReserved)
            {
                throw new BadHttpRequestException("The seat is already reserved");
            }

            Reservation reservation = _mapper.Map<Reservation>(createReservationDto);
            await _reservationRepository.AddAsync(reservation);
            await _unitOfWork.SaveChangesAsync();

            reservation.Match = match;
            reservation.Seat = seat;
            reservation.User = user;

            await _wsHandler.BroadcastSeatsAsync(reservation.MatchId, _serviceProvider);

            return _mapper.Map<ReservationInfoDto>(reservation);
        }
    }
}
