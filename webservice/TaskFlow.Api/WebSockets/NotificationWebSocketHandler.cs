using System.Collections.Concurrent;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;

namespace TaskFlow.Api.WebSockets;

public class NotificationWebSocketHandler
{
    // Dicionário: UserId → WebSocket (cada usuário tem sua conexão)
    private readonly ConcurrentDictionary<Guid, WebSocket> _clients = new();

    public async Task HandleAsync(WebSocket webSocket, Guid userId)
    {
        _clients.TryAdd(userId, webSocket);
        Console.WriteLine($"[WebSocket] - Usuário {userId} conectado! Total: {_clients.Count}");

        var buffer = new byte[1024 * 4];

        // Fica escutando até desconectar
        while (webSocket.State == WebSocketState.Open)
        {
            var result = await webSocket.ReceiveAsync(
                new ArraySegment<byte>(buffer), CancellationToken.None);

            if (result.MessageType == WebSocketMessageType.Close)
            {
                await webSocket.CloseAsync(
                    WebSocketCloseStatus.NormalClosure,
                    "Fechando",
                    CancellationToken.None);
                break;
            }
        }

        _clients.TryRemove(userId, out _);
        Console.WriteLine($"[WebSocket] Usuário {userId} desconectado! Total: {_clients.Count}");
    }

    // Envia notificação para um usuário específico
    public async Task SendToUserAsync(Guid userId, object message)
    {
        if (!_clients.TryGetValue(userId, out var webSocket)) return;
        if (webSocket.State != WebSocketState.Open) return;

        var json = JsonSerializer.Serialize(message);
        var bytes = Encoding.UTF8.GetBytes(json);

        await webSocket.SendAsync(
            new ArraySegment<byte>(bytes),
            WebSocketMessageType.Text,
            true,
            CancellationToken.None
        );

        Console.WriteLine($"[WebSocket] - Notificação enviada para usuário {userId}");
    }
}