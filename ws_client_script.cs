
using System.Net.WebSockets;
using System.Text;

var uri = new Uri("ws://localhost:5134/ws");
using var client = new ClientWebSocket();
await client.ConnectAsync(uri, CancellationToken.None);

var send = Encoding.UTF8.GetBytes("hello");
await client.SendAsync(send, WebSocketMessageType.Text, true, CancellationToken.None);

var buffer = new byte[1024];
var result = await client.ReceiveAsync(buffer, CancellationToken.None);
Console.WriteLine(Encoding.UTF8.GetString(buffer, 0, result.Count)); // Echo: hello