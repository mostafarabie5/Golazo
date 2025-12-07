using AutoMapper;
using Golazo.Backend.Application.Dtos;
using Golazo.Backend.Application.Exceptions;
using Golazo.Backend.Application.Interfaces;
using Golazo.Backend.Domain.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using System.Net.WebSockets;
using System.Text;

namespace Golazo.Backend.Application.Services
{
    public class GetMatchSeatsWebSocketHandler : IGetMatchSeatsWebSocketHandler
    {
        private readonly IServiceProvider _serviceProvider;

        public GetMatchSeatsWebSocketHandler(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }
        public async Task HandleAsync(HttpContext context)
        {
            using var scope = _serviceProvider.CreateScope();
            var seatRepository = scope.ServiceProvider.GetRequiredService<ISeatRepository>();
            var reservationRepository = scope.ServiceProvider.GetRequiredService<IReservationRepository>();
            var matchRepository = scope.ServiceProvider.GetRequiredService<IMatchRepository>();
            var mapper = scope.ServiceProvider.GetRequiredService<IMapper>();


            var socket = await context.WebSockets.AcceptWebSocketAsync();

            var matchIdStr = context.Request.Query["matchId"];

            if (string.IsNullOrEmpty(matchIdStr))
                throw new ArgumentException("Match Id is required");

            Guid matchId = Guid.Parse(matchIdStr!);

            var match = await matchRepository.FindOneAsync(predicate: m => m.Id == matchId) ?? throw new NotFoundException("Match");

            var buffer = new byte[1024 * 4];

            while (socket.State == WebSocketState.Open)
            {
                // Just listening for pings or update requests
                var result = await socket.ReceiveAsync(buffer, CancellationToken.None);

                if (result.MessageType == WebSocketMessageType.Close)
                    break;

                // Get latest available seats
                var seats = await seatRepository.GetAllAsync(predicate: s => s.StadiumId == match.StadiumId);

                var reservations = await reservationRepository.GetAllAsync(
                    predicate: rs => rs.MatchId == matchId,
                    includes: rs => rs.Seat
                    );

                var reservedSeats = reservations.Select(rs => rs.Seat);
                var reservatedSeatsStatusDto = mapper.Map<List<SeatStatusDto>>(reservedSeats);
                foreach (var reservatedSeatStatusDto in reservatedSeatsStatusDto)
                    reservatedSeatStatusDto.IsReserved = true;

                var availableSeats = seats.Where(s => !reservedSeats.Any(r => r.Id == s.Id)).ToList();
                var availableSeatsStatusDto = mapper.Map<List<SeatStatusDto>>(availableSeats);
                foreach (var availableSeatStatusDto in availableSeatsStatusDto)
                    availableSeatStatusDto.IsReserved = false;

                reservatedSeatsStatusDto.AddRange(availableSeatsStatusDto);

                int count = await seatRepository.GetCount(predicate: s => s.StadiumId == match.StadiumId);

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
