using LaravelSharp;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddLaravelSharpHttp();

var app = builder.Build();
app.UseLaravelSharpHttp();
LaravelSharp.Route.Get("/", () => Response.Text("Hello from LaravelSharp!"));
app.MapLaravelSharpRoutes();
app.Run();