using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Http.HttpResults;

var builder = WebApplication.CreateSlimBuilder(args);
var app = builder.Build();

app.UseWebSockets();
app.MapWebSocketEndpoint(); // Extension method

app.Run();