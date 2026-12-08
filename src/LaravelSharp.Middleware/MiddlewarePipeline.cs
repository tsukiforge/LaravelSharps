using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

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

public sealed class LaravelSharpMiddlewareRegistry
{
    private readonly Dictionary<string, Type> _named = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, string[]> _groups = new(StringComparer.OrdinalIgnoreCase);

    public void Register(string name, Type middlewareType)
    {
        if (!typeof(ILaravelSharpMiddleware).IsAssignableFrom(middlewareType))
            throw new ArgumentException($"{middlewareType.Name} must implement ILaravelSharpMiddleware.");
        _named[name] = middlewareType;
    }

    public void Register<TMiddleware>(string name)
        where TMiddleware : ILaravelSharpMiddleware
    {
        Register(name, typeof(TMiddleware));
    }

    public void RegisterGroup(string name, params string[] middleware)
    {
        _groups[name] = middleware;
    }

    public IReadOnlyList<Type> Resolve(IReadOnlyList<string> names)
    {
        var resolved = new List<Type>();
        foreach (var name in names)
        {
            if (_groups.TryGetValue(name, out var grouped))
            {
                foreach (var groupedName in grouped)
                    resolved.Add(ResolveSingle(groupedName));
            }
            else
            {
                resolved.Add(ResolveSingle(name));
            }
        }
        return resolved;
    }

    private Type ResolveSingle(string name)
    {
        if (!_named.TryGetValue(name, out var type))
            throw new InvalidOperationException($"LaravelSharp middleware '{name}' is not registered.");
        return type;
    }
}

public static class LaravelSharpMiddlewareExtensions
{
    public static IServiceCollection AddLaravelSharpMiddleware(
        this IServiceCollection services,
        Action<LaravelSharpMiddlewareRegistry>? configure = null)
    {
        var registry = new LaravelSharpMiddlewareRegistry();
        configure?.Invoke(registry);
        services.AddSingleton(registry);
        return services;
    }

    public static IApplicationBuilder UseLaravelSharpMiddleware(
        this IApplicationBuilder app,
        params Type[] middlewareTypes)
    {
        foreach (var middlewareType in middlewareTypes)
            app.UseMiddleware(middlewareType);
        return app;
    }

    public static async Task ExecuteRouteMiddlewareAsync(
        this IServiceProvider services,
        HttpContext context,
        IReadOnlyList<string> middlewareNames,
        LaravelSharpMiddlewareDelegate terminal)
    {
        if (middlewareNames.Count == 0)
        {
            await terminal(context);
            return;
        }

        var registry = services.GetService<LaravelSharpMiddlewareRegistry>()
            ?? throw new InvalidOperationException(
                "Route middleware requires AddLaravelSharpMiddleware() service registration.");

        var types = registry.Resolve(middlewareNames);
        var instances = types.Select(type =>
            (ILaravelSharpMiddleware)(services.GetService(type)
                ?? ActivatorUtilities.CreateInstance(services, type)));

        await new LaravelSharpPipeline(instances).Build(terminal)(context);
    }
}
