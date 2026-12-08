using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;

namespace LaravelSharp;

public static class RoutingExtensions
{
    public static IEndpointRouteBuilder MapLaravelSharpRoutes(this IEndpointRouteBuilder endpoints)
    {
        foreach (var route in Route.Routes)
        {
            var builder = endpoints.MapMethods(
                route.Pattern,
                [route.Method],
                async (HttpContext context) =>
                {
                    await ExecuteRouteAsync(context, route, route.Handler);
                });

            builder.WithName(route.Name ?? $"{route.Method}_{route.Pattern}");
        }

        var hasUserRoot = Route.Routes.Any(route =>
            route.Method.Equals("GET", StringComparison.OrdinalIgnoreCase) &&
            route.Pattern.TrimEnd('/').Equals(string.Empty, StringComparison.Ordinal));
        if (!hasUserRoot)
        {
            endpoints.MapMethods(
                "/",
                ["GET"],
                async (HttpContext context) =>
                {
                    await Response.Html(WelcomePage.Render()).ExecuteAsync(context);
                });
        }

        return endpoints;
    }

    public static RouteBuilder Named(this RouteBuilder builder, string name) => builder.Name(name);

    public static RouteBuilder Constrained(this RouteBuilder builder, string parameter, string constraint) =>
        builder.Where(parameter, constraint);

    public static RouteBuilder WithMiddleware(this RouteBuilder builder, params string[] middleware) =>
        builder.Middleware(middleware);

    private static async Task ExecuteRouteAsync(
        HttpContext context,
        RouteDefinition route,
        RouteHandler handler)
    {
        await context.RequestServices.ExecuteRouteMiddlewareAsync(
            context,
            route.Middleware,
            async httpContext =>
            {
                var result = await handler(httpContext);
                await result.ExecuteAsync(httpContext);
            });
    }
}
