using AutoMapper;
using Golazo.Backend.Application.Dtos;
using Golazo.Backend.Application.Exceptions;
using Golazo.Backend.Application.Interfaces;
using Golazo.Backend.Domain.Enums;
using Golazo.Backend.Domain.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Collections.Concurrent;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;

namespace Golazo.Backend.Application.Services
{
    public class GetMatchSeatsWebSocketHandler : IGetMatchSeatsWebSocketHandler
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<GetMatchSeatsWebSocketHandler> _logger;

        private static readonly ConcurrentDictionary<WebSocket, Guid> _socketMatchMap = new();

        public GetMatchSeatsWebSocketHandler(
            IServiceProvider serviceProvider,
            ILogger<GetMatchSeatsWebSocketHandler> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        public async Task HandleAsync(HttpContext context)
        {
            if (!context.WebSockets.IsWebSocketRequest)
            {
                context.Response.StatusCode = 400;
                await context.Response.WriteAsync("WebSocket request expected");
                return;
            }

            //if (!context.User.Identity?.IsAuthenticated ?? true)
            //{
            //    context.Response.StatusCode = 401;
            //    _logger.LogWarning("Unauthorized WebSocket connection attempt from IP {IP}", context.Connection.RemoteIpAddress);
            //    await context.Response.WriteAsync("Authentication required");
            //    return;
            //}

            //var requiredRoles = new[] { UserRoles.Admin.ToString(), UserRoles.Fan.ToString() };
            //var hasRole = requiredRoles.Any(role => context.User.IsInRole(role));

            //if (!hasRole)
            //{
            //    context.Response.StatusCode = 403;
            //    _logger.LogWarning("Forbidden WebSocket connection attempt from User {UserId}", context.User.Identity.Name);
            //    await context.Response.WriteAsync("Insufficient permissions");
            //    return;
            //}

            var matchIdStr = context.Request.Query["matchId"];
            if (string.IsNullOrEmpty(matchIdStr) || !Guid.TryParse(matchIdStr, out var matchId))
            {
                context.Response.StatusCode = 400;
                await context.Response.WriteAsync("Valid matchId is required");
                return;
            }

            WebSocket? socket = null;

            try
            {
                socket = await context.WebSockets.AcceptWebSocketAsync();

                CustomWebSocketManager.Add(socket);
                _socketMatchMap.TryAdd(socket, matchId);

                _logger.LogInformation("WebSocket connected for match {MatchId}", matchId);

                await SendSeatsToClient(socket, matchId);

                var buffer = new byte[1024 * 4];

                while (socket.State == WebSocketState.Open)
                {
                    var result = await socket.ReceiveAsync(
                        new ArraySegment<byte>(buffer),
                        CancellationToken.None);

                    if (result.MessageType == WebSocketMessageType.Close)
                    {
                        _logger.LogInformation("Client requested close for match {MatchId}", matchId);
                        await socket.CloseAsync(
                        WebSocketCloseStatus.NormalClosure,
                        "Closing",
                        CancellationToken.None
                    );
                        break;
                    }

                    if (result.MessageType == WebSocketMessageType.Text)
                    {
                        var message = Encoding.UTF8.GetString(buffer, 0, result.Count);

                        if (message.Equals("refresh", StringComparison.OrdinalIgnoreCase))
                        {
                            _logger.LogDebug("Refresh requested for match {MatchId}", matchId);
                            await SendSeatsToClient(socket, matchId);
                        }
                    }
                }
            }
            catch (WebSocketException wsEx)
            {
                _logger.LogWarning(wsEx, "WebSocket connection error for match {MatchId}", matchId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error handling WebSocket for match {MatchId}", matchId);

                if (socket?.State == WebSocketState.Open)
                {
                    try
                    {
                        var errorMsg = JsonSerializer.Serialize(new { error = "An error occurred" });
                        var errorBytes = Encoding.UTF8.GetBytes(errorMsg);
                        await socket.SendAsync(errorBytes, WebSocketMessageType.Text, true, CancellationToken.None);
                    }
                    catch
                    {
                    }
                }
            }
            finally
            {
                if (socket != null)
                {
                    _socketMatchMap.TryRemove(socket, out _);
                    CustomWebSocketManager.TryRemove(socket);

                    if (socket.State == WebSocketState.Open || socket.State == WebSocketState.CloseReceived)
                    {
                        try
                        {
                            await socket.CloseAsync(
                                WebSocketCloseStatus.NormalClosure,
                                "Connection closed",
                                CancellationToken.None);
                        }
                        catch (Exception ex)
                        {
                            _logger.LogWarning(ex, "Error closing WebSocket for match {MatchId}", matchId);
                        }
                    }

                    socket.Dispose();
                    _logger.LogInformation("WebSocket cleaned up for match {MatchId}", matchId);
                }
            }
        }

        private async Task SendSeatsToClient(WebSocket socket, Guid matchId)
        {
            using var scope = _serviceProvider.CreateScope();
            var seatRepository = scope.ServiceProvider.GetRequiredService<ISeatRepository>();
            var reservationRepository = scope.ServiceProvider.GetRequiredService<IReservationRepository>();
            var matchRepository = scope.ServiceProvider.GetRequiredService<IMatchRepository>();
            var mapper = scope.ServiceProvider.GetRequiredService<IMapper>();

            var resultDto = await GetSeats(
                seatRepository,
                reservationRepository,
                matchRepository,
                mapper,
                matchId);

            var json = JsonSerializer.Serialize(resultDto);
            var bytes = Encoding.UTF8.GetBytes(json);

            if (socket.State == WebSocketState.Open)
            {
                await socket.SendAsync(bytes, WebSocketMessageType.Text, true, CancellationToken.None);
            }
        }

        public async Task BroadcastSeatsAsync(Guid matchId, IServiceProvider serviceProvider)
        {
            try
            {
                using var scope = serviceProvider.CreateScope();
                var seatRepository = scope.ServiceProvider.GetRequiredService<ISeatRepository>();
                var reservationRepository = scope.ServiceProvider.GetRequiredService<IReservationRepository>();
                var matchRepository = scope.ServiceProvider.GetRequiredService<IMatchRepository>();
                var mapper = scope.ServiceProvider.GetRequiredService<IMapper>();

                var resultDto = await GetSeats(
                    seatRepository,
                    reservationRepository,
                    matchRepository,
                    mapper,
                    matchId);

                // Only broadcast to clients watching THIS specific match
                var matchClients = _socketMatchMap
                    .Where(kvp => kvp.Value == matchId)
                    .Select(kvp => kvp.Key)
                    .ToList();

                if (matchClients.Any())
                {
                    _logger.LogInformation("Broadcasting seat updates to {Count} clients for match {MatchId}",
                        matchClients.Count, matchId);

                    await CustomWebSocketManager.BroadcastAsync(resultDto, matchClients);
                }
                else
                {
                    _logger.LogDebug("No active clients for match {MatchId}, skipping broadcast", matchId);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error broadcasting seats for match {MatchId}", matchId);
            }
        }

        private async Task<PaginatedResultDto<SeatStatusDto>> GetSeats(
            ISeatRepository seatRepository,
            IReservationRepository reservationRepository,
            IMatchRepository matchRepository,
            IMapper mapper,
            Guid matchId)
        {
            var match = await matchRepository.FindOneAsync(m => m.Id == matchId)
                ?? throw new NotFoundException("Match");

            var seats = await seatRepository.GetAllAsync(s => s.StadiumId == match.StadiumId);
            var reservations = await reservationRepository.GetAllAsync(
                rs => rs.MatchId == matchId,
                includes: rs => rs.Seat
            );

            // Use HashSet for O(1) lookup instead of O(n) for each seat
            var reservedSeatIds = reservations.Select(rs => rs.SeatId).ToHashSet();

            var allSeatDtos = seats
                .OrderBy(seat => seat.RowNumber)
                .ThenBy(seat => seat.SeatNumber)
                .Select(seat =>
                {
                    var dto = mapper.Map<SeatStatusDto>(seat);
                    dto.IsReserved = reservedSeatIds.Contains(seat.Id);
                    return dto;
                })
                .ToList();

            _logger.LogInformation("Total count: {seats},{s}", seats.Count, allSeatDtos.Count);

            return new PaginatedResultDto<SeatStatusDto>
            {
                Items = allSeatDtos,
                PageIndex = 1,
                PageSize = seats.Count,
                TotalCount = seats.Count
            };
        }
    }
}