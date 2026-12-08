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

    [Fact]
    public void Named_Route_Is_Registered()
    {
        Route.Reset();

        Route.Get("/users", () => Results.Ok()).Name("users.index");

        Assert.Equal("users.index", Assert.Single(Route.Routes).Name);
    }

    [Fact]
    public void Constraint_Is_Applied_To_Pattern()
    {
        Route.Reset();

        Route.Get("/users/{id}", () => Results.Ok()).Where("id", "int");

        Assert.Equal("/users/{id:int}", Assert.Single(Route.Routes).Pattern);
    }

    [Fact]
    public void Duplicate_Route_Is_Rejected()
    {
        Route.Reset();
        Route.Get("/users", () => Results.Ok());

        Assert.Throws<InvalidOperationException>(() =>
            Route.Get("/users", () => Results.Ok()));
    }

    [Fact]
    public void Duplicate_Named_Route_Is_Rejected()
    {
        Route.Reset();
        Route.Get("/a", () => Results.Ok()).Name("same");

        Assert.Throws<InvalidOperationException>(() =>
            Route.Get("/b", () => Results.Ok()).Name("same"));
    }
}
