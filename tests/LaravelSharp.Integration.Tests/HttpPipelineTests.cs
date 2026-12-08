using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using System.Net;

namespace LaravelSharp.Integration.Tests;

public sealed class HttpPipelineTests
{
    [Fact]
    public async Task Hello_World_Renders_Welcome_Page_And_Json_Api()
    {
        await using var app = await BuildAppAsync();
        var client = app.GetTestClient();

        var root = await client.GetAsync("/");
        Assert.Equal(HttpStatusCode.OK, root.StatusCode);
        Assert.Equal("text/html", root.Content.Headers.ContentType?.MediaType);
        Assert.Contains("The elegance of Laravel, powered by C#.",
            await root.Content.ReadAsStringAsync());

        var welcomeApi = await client.GetAsync("/api/welcome");
        Assert.Equal(HttpStatusCode.OK, welcomeApi.StatusCode);
        Assert.Contains("\"message\":\"Welcome to LaravelSharp!\"",
            await welcomeApi.Content.ReadAsStringAsync());

        var user = await client.GetAsync("/users/42");
        Assert.Equal(HttpStatusCode.OK, user.StatusCode);
        Assert.Contains("\"id\":42", await user.Content.ReadAsStringAsync());

        var missing = await client.GetAsync("/users/not-an-int");
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Unknown_Route_Returns_404_Json()
    {
        await using var app = await BuildAppAsync();
        var response = await app.GetTestClient().GetAsync("/missing");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Contains("Not found", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task New_Project_Root_Returns_Welcome_Html()
    {
        Route.Reset();
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        builder.Services.AddLaravelSharp(builder.Environment);
        builder.Services.AddLaravelSharpHttp();
        await using var app = builder.Build();
        app.UseLaravelSharp();
        app.UseLaravelSharpHttp();
        app.MapLaravelSharpRoutes();
        await app.StartAsync();

        var response = await app.GetTestClient().GetAsync("/");
        var body = await response.Content.ReadAsStringAsync();
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("text/html", response.Content.Headers.ContentType?.MediaType);
        Assert.Contains("LaravelSharp", body);
        Assert.Contains("The elegance of Laravel, powered by C#.", body);
    }

    [Fact]
    public async Task User_Root_Route_Takes_Priority_Over_Welcome()
    {
        Route.Reset();
        Route.Get("/", () => Response.Text("Custom root"));
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        builder.Services.AddLaravelSharp(builder.Environment);
        builder.Services.AddLaravelSharpHttp();
        await using var app = builder.Build();
        app.UseLaravelSharp();
        app.UseLaravelSharpHttp();
        app.MapLaravelSharpRoutes();
        await app.StartAsync();

        var response = await app.GetTestClient().GetAsync("/");
        var body = await response.Content.ReadAsStringAsync();
        Assert.Equal("Custom root", body);
        Assert.DoesNotContain("LaravelSharp", body);
    }

    [Fact]
    public async Task Wrong_Method_Returns_405_Json()
    {
        await using var app = await BuildAppAsync();
        var response = await app.GetTestClient().PostAsync("/", null);

        Assert.Equal(HttpStatusCode.MethodNotAllowed, response.StatusCode);
        Assert.Contains("Method not allowed", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Route_Middleware_Executes_In_Order()
    {
        Route.Reset();
        Route.Get("/ordered", () => Results.Text("ok"))
            .WithMiddleware("first", "second");

        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        builder.Services.AddLaravelSharp(builder.Environment);
        builder.Services.AddLaravelSharpHttp();
        builder.Services.AddLaravelSharpMiddleware(registry =>
        {
            registry.Register<FirstMiddleware>("first");
            registry.Register<SecondMiddleware>("second");
        });

        await using var app = builder.Build();
        app.UseLaravelSharp();
        app.UseLaravelSharpHttp();
        app.MapLaravelSharpRoutes();
        await app.StartAsync();

        var response = await app.GetTestClient().GetAsync("/ordered");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("first,second", response.Headers.GetValues("X-Middleware-Order").Single());
    }

    [Fact]
    public async Task Production_Exception_Does_Not_Expose_Details()
    {
        Route.Reset();
        Route.Get("/error", (Func<IResult>)(() => throw new InvalidOperationException("secret database detail")));

        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        builder.Environment.EnvironmentName = "Production";
        builder.Services.AddLaravelSharp(builder.Environment);
        builder.Services.AddLaravelSharpHttp();

        await using var app = builder.Build();
        app.UseLaravelSharp();
        app.UseLaravelSharpHttp();
        app.MapLaravelSharpRoutes();
        await app.StartAsync();

        var response = await app.GetTestClient().GetAsync("/error");
        var body = await response.Content.ReadAsStringAsync();
        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        Assert.Contains("Internal server error", body);
        Assert.DoesNotContain("secret database detail", body);
    }

    private static async Task<WebApplication> BuildAppAsync()
    {
        Route.Reset();
        Route.Get("/", () => Response.Html(WelcomePage.Render()));
        Route.Get("/api/welcome", () => Response.Json(new { message = "Welcome to LaravelSharp!" }));
        Route.Get("/users/{id}", (int id) => Response.Json(new { id }))
            .Where("id", "int");

        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        builder.Services.AddLaravelSharp(builder.Environment);
        builder.Services.AddLaravelSharpHttp();

        var app = builder.Build();
        app.UseLaravelSharp();
        app.UseLaravelSharpHttp();
        app.MapLaravelSharpRoutes();
        await app.StartAsync();
        return app;
    }

    private sealed class FirstMiddleware : ILaravelSharpMiddleware
    {
        public async Task InvokeAsync(HttpContext context, LaravelSharpMiddlewareDelegate next)
        {
            context.Response.Headers["X-Middleware-Order"] = "first";
            await next(context);
        }
    }

    private sealed class SecondMiddleware : ILaravelSharpMiddleware
    {
        public async Task InvokeAsync(HttpContext context, LaravelSharpMiddlewareDelegate next)
        {
            var first = context.Response.Headers["X-Middleware-Order"].ToString();
            context.Response.Headers["X-Middleware-Order"] = first + ",second";
            await next(context);
        }
    }
}
