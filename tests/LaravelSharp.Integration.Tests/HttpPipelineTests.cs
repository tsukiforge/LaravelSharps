using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using System.Net;

namespace LaravelSharp.Integration.Tests;

public sealed class HttpPipelineTests
{
    [Fact]
    public async Task LaravelSharp_Routes_Json_And_Parameter_Binding()
    {
        Route.Reset();
        Route.Get("/", () => Response.Json(new { message = "Welcome" }));
        Route.Get("/users/{id}", (int id) => Response.Json(new { id }));

        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        builder.Services.AddLaravelSharp(builder.Environment);
        builder.Services.AddLaravelSharpHttp();

        await using var app = builder.Build();
        app.UseLaravelSharp();
        app.UseLaravelSharpHttp();
        app.MapLaravelSharpRoutes();
        await app.StartAsync();

        var client = app.GetTestClient();
        var root = await client.GetAsync("/");
        Assert.Equal(HttpStatusCode.OK, root.StatusCode);
        Assert.Contains("Welcome", await root.Content.ReadAsStringAsync());

        var user = await client.GetAsync("/users/42");
        Assert.Equal(HttpStatusCode.OK, user.StatusCode);
        Assert.Contains("\"id\":42", await user.Content.ReadAsStringAsync());
    }
}
