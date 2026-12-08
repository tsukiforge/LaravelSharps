using LaravelSharp;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddLaravelSharp(builder.Environment);
builder.Services.AddLaravelSharpHttp();

var app = builder.Build();
app.UseLaravelSharp();
app.UseLaravelSharpHttp();

LaravelSharp.Route.Get("/", () => Response.Html(WelcomePage.Render()));

LaravelSharp.Route.Get("/api/welcome", () => Response.Json(new
{
    message = "Welcome to LaravelSharp!"
}));

LaravelSharp.Route.Get("/users/{id}", (int id) => Response.Json(new { id }));

app.MapLaravelSharpRoutes();
app.Run();
