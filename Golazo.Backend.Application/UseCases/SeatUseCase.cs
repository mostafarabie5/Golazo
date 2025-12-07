using AutoMapper;
using Golazo.Backend.Application.Dtos;
using Golazo.Backend.Application.Exceptions;
using Golazo.Backend.Application.Interfaces;
using Golazo.Backend.Domain.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Net.WebSockets;
using System.Text;

namespace Golazo.Backend.Application.UseCases
{
    public class SeatUseCase : ISeatUseCase
    {
        private readonly ISeatRepository _seatRepository;
        private readonly IMatchRepository _matchRepository;
        private readonly IReservationRepository _reservationRepository;
        private readonly IUnitOfWork _unitOfWork;
        private ILogger<SeatUseCase> _logger;
        private readonly IMapper _mapper;

        public SeatUseCase(ISeatRepository seatRepository, IMatchRepository matchRepository, IReservationRepository reservationRepository, IUnitOfWork unitOfWork, ILogger<SeatUseCase> logger, IMapper mapper)
        {
            _seatRepository = seatRepository;
            _matchRepository = matchRepository;
            _reservationRepository = reservationRepository;
            _unitOfWork = unitOfWork;
            _logger = logger;
            _mapper = mapper;
        }

        public async Task GetMatchSeatsWebSocketHandler(HttpContext context)
        {
            var socket = await context.WebSockets.AcceptWebSocketAsync();

            var matchId = context.Request.Query["matchId"];

            var match = await _matchRepository.FindOneAsync(predicate: m => m.Id == matchId) ?? throw new NotFoundException("Match");

            var buffer = new byte[1024 * 4];

            while (socket.State == WebSocketState.Open)
            {
                // Just listening for pings or update requests
                var result = await socket.ReceiveAsync(buffer, CancellationToken.None);

                if (result.MessageType == WebSocketMessageType.Close)
                    break;

                // Get latest available seats
                var seats = await _seatRepository.GetAllAsync(predicate: s => s.StadiumId == match.StadiumId);

                var reservations = await _reservationRepository.GetAllAsync(
                    predicate: rs => rs.MatchId == matchId,
                    includes: rs => rs.Seat
                    );

                var reservedSeats = reservations.Select(rs => rs.Seat);
                var reservatedSeatsStatusDto = _mapper.Map<List<SeatStatusDto>>(reservedSeats);
                foreach (var reservatedSeatStatusDto in reservatedSeatsStatusDto)
                    reservatedSeatStatusDto.IsReserved = true;

                var availableSeats = seats.Where(s => !reservedSeats.Any(r => r.Id == s.Id)).ToList();
                var availableSeatsStatusDto = _mapper.Map<List<SeatStatusDto>>(availableSeats);
                foreach (var availableSeatStatusDto in availableSeatsStatusDto)
                    availableSeatStatusDto.IsReserved = false;

                reservatedSeatsStatusDto.AddRange(availableSeatsStatusDto);

                int count = await _seatRepository.GetCount(predicate: s => s.StadiumId == match.StadiumId);

                var resultDto = new PaginatedResultDto<SeatStatusDto>
                {
                    Items = reservatedSeatsStatusDto,
                    PageIndex = 1,
                    PageSize = count,
                    TotalCount = count
                };
                // Send back a JSON payload
                var json = System.Text.Json.JsonSerializer.Serialize(resultDto);
                var bytes = Encoding.UTF8.GetBytes(json);

                await socket.SendAsync(bytes, WebSocketMessageType.Text, true, CancellationToken.None);
            }
            await socket.CloseAsync(WebSocketCloseStatus.NormalClosure, "closed", CancellationToken.None);
        }
    }
}
