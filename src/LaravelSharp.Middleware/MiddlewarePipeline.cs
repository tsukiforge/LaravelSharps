using Microsoft.AspNetCore.Http;

namespace LaravelSharp;

public delegate Task LaravelSharpMiddlewareDelegate(HttpContext context);

public interface ILaravelSharpMiddleware
{
    Task InvokeAsync(HttpContext context, LaravelSharpMiddlewareDelegate next);
}

public sealed class LaravelSharpPipeline
{
    private readonly IReadOnlyList<ILaravelSharpMiddleware> _middleware;

    public LaravelSharpPipeline(IEnumerable<ILaravelSharpMiddleware> middleware)
    {
        _middleware = middleware.ToArray();
    }

    public LaravelSharpMiddlewareDelegate Build(LaravelSharpMiddlewareDelegate terminal)
    {
        LaravelSharpMiddlewareDelegate next = terminal;

        for (var i = _middleware.Count - 1; i >= 0; i--)
        {
            var current = _middleware[i];
            var previous = next;
            next = context => current.InvokeAsync(context, previous);
        }

        return next;
    }
}
