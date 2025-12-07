using AutoMapper;
using Golazo.Backend.Application.Dtos;
using Golazo.Backend.Application.Exceptions;
using Golazo.Backend.Application.Interfaces;
using Golazo.Backend.Domain.Entities;
using Golazo.Backend.Domain.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Linq.Expressions;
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
            bool haveTicket = await _reservationRepository.ExistAsync(
                predicate: r => r.UserId == createReservationDto.UserId && r.MatchId == createReservationDto.MatchId);
            if (haveTicket)
            {
                throw new BadHttpRequestException("You already have a ticket for that match");
            }

            var user = await _userRepository.FindByIdAsync(createReservationDto.UserId) ?? throw new NotFoundException("User");

            Expression<Func<Match, object>>[]? matchIncludes =
                {
                m=>m.HomeTeam,
                m=>m.AwayTeam,
                m=>m.Stadium,
                m=>m.Referee,
                m=>m.Linesman1,
                m=>m.Linesman2
            };
            var match = await _matchRepository.FindOneAsync(
                predicate: m => m.Id == createReservationDto.MatchId,
                includes: matchIncludes) ?? throw new NotFoundException("Match");


            Expression<Func<Seat, object>>[]? seatIncludes =
            {
               s=>s.Stadium
            };

            var seat = await _seatRepository.FindOneAsync(
                predicate: s => s.Id == createReservationDto.SeatId,
                includes: seatIncludes) ?? throw new NotFoundException("Seat");

            if (match.ScheduledDateTime < DateTimeOffset.UtcNow)
                throw new BadHttpRequestException("Reservation for this match is no longer available.");

            bool isSeatReserved = await _reservationRepository.ExistAsync(predicate: r => r.MatchId == match.Id && r.SeatId == seat.Id);
            if (isSeatReserved)
            {
                throw new BadHttpRequestException("This seat has already been reserved by another user.");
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
        public async Task CancelReservation(Guid userId, Guid id)
        {
            Expression<Func<Reservation, bool>> predicate = r => r.Id == id;

            var reservation = await _reservationRepository.FindOneAsync(
                predicate: predicate,
                includes: r => r.Match) ?? throw new BadHttpRequestException("You do not have a reservation for this match.");

            if (reservation.UserId != userId)
                throw new UnauthorizedAccessException();

            if (DateTimeOffset.UtcNow.AddDays(3) > reservation.Match.ScheduledDateTime)
                throw new BadHttpRequestException("Reservations cannot be canceled within 3 days of the match.");

            await _reservationRepository.DeleteAsync(predicate);
            await _wsHandler.BroadcastSeatsAsync(reservation.MatchId, _serviceProvider);
        }
    }
}
