using Microsoft.Extensions.Logging;
using System.Collections.Concurrent;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;

namespace Golazo.Backend.Application.Services
{
    public static class CustomWebSocketManager
    {
        // Use ConcurrentDictionary for proper removal by socket reference
        private static readonly ConcurrentDictionary<WebSocket, byte> _connectedClients = new();
        private static ILogger? _logger;

        public static void SetLogger(ILogger logger)
        {
            _logger = logger;
        }

        public static IEnumerable<WebSocket> ConnectedClients => _connectedClients.Keys;

        public static void Add(WebSocket socket)
        {
            _connectedClients.TryAdd(socket, 0);
            _logger?.LogInformation("WebSocket connected. Total connections: {Count}", _connectedClients.Count);
        }

        public static bool TryRemove(WebSocket socket)
        {
            var removed = _connectedClients.TryRemove(socket, out _);
            if (removed)
            {
                _logger?.LogInformation("WebSocket disconnected. Total connections: {Count}", _connectedClients.Count);
            }
            return removed;
        }

        public static int GetConnectionCount() => _connectedClients.Count;

        /// <summary>
        /// Broadcasts a message to all connected WebSocket clients
        /// </summary>
        public static async Task BroadcastAsync(object message, CancellationToken cancellationToken = default)
        {
            await BroadcastAsync(message, ConnectedClients, cancellationToken);
        }

        /// <summary>
        /// Broadcasts a message to specific WebSocket clients
        /// </summary>
        public static async Task BroadcastAsync(
            object message,
            IEnumerable<WebSocket> targetSockets,
            CancellationToken cancellationToken = default)
        {
            var json = JsonSerializer.Serialize(message);
            var buffer = Encoding.UTF8.GetBytes(json);
            var segment = new ArraySegment<byte>(buffer);

            var sendTasks = new List<Task>();
            var socketsToRemove = new List<WebSocket>();

            foreach (var socket in targetSockets)
            {
                if (socket.State == WebSocketState.Open)
                {
                    // Send messages concurrently to avoid blocking
                    sendTasks.Add(SendSafeAsync(socket, segment, socketsToRemove, cancellationToken));
                }
                else if (socket.State == WebSocketState.Aborted ||
                         socket.State == WebSocketState.Closed)
                {
                    socketsToRemove.Add(socket);
                }
            }

            // Wait for all sends to complete
            await Task.WhenAll(sendTasks);

            // Clean up dead connections
            foreach (var socket in socketsToRemove)
            {
                TryRemove(socket);
                socket.Dispose();
            }

            if (socketsToRemove.Count > 0)
            {
                _logger?.LogInformation("Removed {Count} dead WebSocket connections", socketsToRemove.Count);
            }
        }

        private static async Task SendSafeAsync(
            WebSocket socket,
            ArraySegment<byte> segment,
            List<WebSocket> socketsToRemove,
            CancellationToken cancellationToken)
        {
            try
            {
                await socket.SendAsync(segment, WebSocketMessageType.Text, true, cancellationToken);
            }
            catch (WebSocketException wsEx)
            {
                _logger?.LogWarning(wsEx, "Failed to send message to WebSocket. State: {State}", socket.State);
                socketsToRemove.Add(socket);
            }
            catch (ObjectDisposedException)
            {
                _logger?.LogWarning("Attempted to send to disposed WebSocket");
                socketsToRemove.Add(socket);
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Unexpected error sending WebSocket message");
                socketsToRemove.Add(socket);
            }
        }

        /// <summary>
        /// Closes and removes all WebSocket connections
        /// </summary>
        public static async Task CloseAllAsync(CancellationToken cancellationToken = default)
        {
            var closeTasks = new List<Task>();

            foreach (var socket in ConnectedClients.ToList())
            {
                if (socket.State == WebSocketState.Open)
                {
                    closeTasks.Add(CloseSocketSafeAsync(socket, cancellationToken));
                }
                else
                {
                    TryRemove(socket);
                    socket.Dispose();
                }
            }

            await Task.WhenAll(closeTasks);
            _connectedClients.Clear();
            _logger?.LogInformation("All WebSocket connections closed");
        }

        private static async Task CloseSocketSafeAsync(WebSocket socket, CancellationToken cancellationToken)
        {
            try
            {
                await socket.CloseAsync(
                    WebSocketCloseStatus.NormalClosure,
                    "Server shutdown",
                    cancellationToken);
            }
            catch (Exception ex)
            {
                _logger?.LogWarning(ex, "Error closing WebSocket");
            }
            finally
            {
                TryRemove(socket);
                socket.Dispose();
            }
        }
    }
}