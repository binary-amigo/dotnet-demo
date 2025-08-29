using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Hello World!");
app.MapGet("/hello", () => "Hello from the /hello endpoint!");
app.MapGet("/greet/{name}", (string name) => $"Hello, {name}!");
app.MapGet("/time", () => $"Current time is: {DateTime.Now}");

await app.RunAsync();
