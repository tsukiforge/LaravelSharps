using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace LaravelSharp;

public sealed record RouteDefinition(
    string Method,
    string Pattern,
    Delegate Handler,
    IReadOnlyList<string> Middleware,
    string? Name,
    IReadOnlyDictionary<string, string> Constraints);

public sealed class RouteCollection
{
    private readonly List<RouteDefinition> _routes = [];

    public IReadOnlyList<RouteDefinition> Routes => _routes;

    internal void Add(RouteDefinition route) => _routes.Add(route);

    public void Clear() => _routes.Clear();
}

public sealed class RouteGroup
{
    private readonly string _prefix;
    private readonly IReadOnlyList<string> _middleware;

    public RouteGroup(string prefix = "", IEnumerable<string>? middleware = null)
    {
        _prefix = prefix.TrimEnd('/');
        _middleware = middleware?.ToArray() ?? [];
    }

    public void Get(string pattern, Func<IResult> handler) =>
        Route.Get(Join(pattern), handler, _middleware);

    public void Post(string pattern, Func<IResult> handler) =>
        Route.Post(Join(pattern), handler, _middleware);

    private string Join(string pattern)
    {
        if (string.IsNullOrEmpty(_prefix)) return pattern.StartsWith('/') ? pattern : "/" + pattern;
        if (string.IsNullOrEmpty(pattern) || pattern == "/") return _prefix;
        return _prefix + (pattern.StartsWith('/') ? pattern : "/" + pattern);
    }
}

public static class Route
{
    private static readonly RouteCollection Collection = new();
    private static readonly object Sync = new();

    public static IReadOnlyList<RouteDefinition> Routes => Collection.Routes;

    public static void Get(string pattern, Func<IResult> handler, IReadOnlyList<string>? middleware = null) =>
        Add("GET", pattern, handler, middleware);

    public static void Get(string pattern, Func<string, IResult> handler, IReadOnlyList<string>? middleware = null) =>
        Add("GET", pattern, handler, middleware);

    public static void Get(string pattern, Func<int, IResult> handler, IReadOnlyList<string>? middleware = null) =>
        Add("GET", pattern, handler, middleware);

    public static void Get(string pattern, Func<int, Task<IResult>> handler, IReadOnlyList<string>? middleware = null) =>
        Add("GET", pattern, handler, middleware);

    public static void Post(string pattern, Func<IResult> handler, IReadOnlyList<string>? middleware = null) =>
        Add("POST", pattern, handler, middleware);

    public static void Put(string pattern, Func<IResult> handler, IReadOnlyList<string>? middleware = null) =>
        Add("PUT", pattern, handler, middleware);

    public static void Patch(string pattern, Func<IResult> handler, IReadOnlyList<string>? middleware = null) =>
        Add("PATCH", pattern, handler, middleware);

    public static void Delete(string pattern, Func<IResult> handler, IReadOnlyList<string>? middleware = null) =>
        Add("DELETE", pattern, handler, middleware);

    public static RouteGroup Group(string prefix, params string[] middleware) => new(prefix, middleware);

    public static void Reset()
    {
        lock (Sync)
        {
            Collection.Clear();
        }
    }

    private static void Add(string method, string pattern, Delegate handler, IReadOnlyList<string>? middleware)
    {
        lock (Sync)
        {
            Collection.Add(new RouteDefinition(
                method,
                Normalize(pattern),
                handler,
                middleware ?? [],
                null,
                new Dictionary<string, string>()));
        }
    }

    private static string Normalize(string pattern) =>
        pattern.StartsWith('/') ? pattern : "/" + pattern;
}
