using Microsoft.AspNetCore.Http;

namespace LaravelSharp.Routing.Tests;

public sealed class RouteTests
{
    [Fact]
    public void Get_Registers_Normalized_Route()
    {
        Route.Reset();

        Route.Get("/users/{id}", (int id) => Results.Json(new { id }));

        var route = Assert.Single(Route.Routes);
        Assert.Equal("GET", route.Method);
        Assert.Equal("/users/{id}", route.Pattern);
    }

    [Fact]
    public void Group_Prefixes_Routes()
    {
        Route.Reset();
        var group = Route.Group("/api");

        group.Get("/health", () => Results.Ok());

        var route = Assert.Single(Route.Routes);
        Assert.Equal("/api/health", route.Pattern);
    }

    [Fact]
    public void Http_Verbs_Are_Registered()
    {
        Route.Reset();

        Route.Get("/items", () => Results.Ok());
        Route.Post("/items", () => Results.Ok());
        Route.Put("/items", () => Results.Ok());
        Route.Patch("/items", () => Results.Ok());
        Route.Delete("/items", () => Results.Ok());

        Assert.Equal(5, Route.Routes.Count);
        Assert.Equal(["GET", "POST", "PUT", "PATCH", "DELETE"],
            Route.Routes.Select(route => route.Method));
    }
}
