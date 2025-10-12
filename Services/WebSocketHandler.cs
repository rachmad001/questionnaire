using System.Net.WebSockets;
using System.Text;

namespace QuestionnaireApi.Services
{
    public class WebSocketHandler
    {
        private readonly List<WebSocket> _sockets = new();

        public async Task HandleAsync(HttpContext context)
        {
            if (context.WebSockets.IsWebSocketRequest)
            {
                var socket = await context.WebSockets.AcceptWebSocketAsync();
                _sockets.Add(socket);


                // ✅ Send welcome message on connect
                var welcomeMessage = Encoding.UTF8.GetBytes("this is socket server");
                await socket.SendAsync(
                    new ArraySegment<byte>(welcomeMessage),
                    WebSocketMessageType.Text,
                    true,
                    CancellationToken.None
                );
                
                var buffer = new byte[1024 * 4];
                while (socket.State == WebSocketState.Open)
                {
                    var result = await socket.ReceiveAsync(new ArraySegment<byte>(buffer), CancellationToken.None);
                    if (result.MessageType == WebSocketMessageType.Close)
                        _sockets.Remove(socket);
                }
            }
            else
            {
                context.Response.StatusCode = 400;
            }
        }

        public async Task BroadcastAsync(string message)
        {
            var msgBytes = Encoding.UTF8.GetBytes(message);
            var segment = new ArraySegment<byte>(msgBytes);

            foreach (var socket in _sockets.ToList())
            {
                if (socket.State == WebSocketState.Open)
                    await socket.SendAsync(segment, WebSocketMessageType.Text, true, CancellationToken.None);
            }
        }
    }
}
