using Microsoft.AspNetCore.Http;

namespace LaravelSharp;

public delegate Task<IResult> RouteHandler(HttpContext context);

public sealed record RouteDefinition(
    string Method,
    string Pattern,
    RouteHandler Handler,
    IReadOnlyList<string> Middleware,
    string? Name,
    IReadOnlyDictionary<string, string> Constraints);

public sealed class RouteCollection
{
    private readonly object _sync = new();
    private readonly List<RouteDefinition> _routes = [];

    public IReadOnlyList<RouteDefinition> Routes
    {
        get
        {
            lock (_sync)
            {
                return _routes.ToArray();
            }
        }
    }

    internal RouteDefinition Add(RouteDefinition route)
    {
        lock (_sync)
        {
            var duplicate = _routes.Any(existing =>
                existing.Method.Equals(route.Method, StringComparison.OrdinalIgnoreCase) &&
                Normalize(existing.Pattern).Equals(Normalize(route.Pattern), StringComparison.OrdinalIgnoreCase));

            if (duplicate)
                throw new InvalidOperationException(
                    $"Duplicate route '{route.Method} {route.Pattern}' is already registered.");

            if (route.Name is not null &&
                _routes.Any(existing => existing.Name?.Equals(route.Name, StringComparison.OrdinalIgnoreCase) == true))
                throw new InvalidOperationException($"Duplicate named route '{route.Name}'.");

            _routes.Add(route);
            return route;
        }
    }

    internal void Update(RouteDefinition current, RouteDefinition updated)
    {
        lock (_sync)
        {
            var duplicate = _routes.Any(existing =>
                !ReferenceEquals(existing, current) &&
                existing.Method.Equals(updated.Method, StringComparison.OrdinalIgnoreCase) &&
                Normalize(existing.Pattern).Equals(Normalize(updated.Pattern), StringComparison.OrdinalIgnoreCase));
            if (duplicate)
                throw new InvalidOperationException(
                    $"Duplicate route '{updated.Method} {updated.Pattern}' is already registered.");

            if (updated.Name is not null &&
                _routes.Any(existing => !ReferenceEquals(existing, current) &&
                    existing.Name?.Equals(updated.Name, StringComparison.OrdinalIgnoreCase) == true))
                throw new InvalidOperationException($"Duplicate named route '{updated.Name}'.");

            var index = _routes.FindIndex(existing => ReferenceEquals(existing, current));
            if (index >= 0) _routes[index] = updated;
        }
    }

    public void Clear()
    {
        lock (_sync) _routes.Clear();
    }

    private static string Normalize(string pattern) =>
        pattern.StartsWith('/') ? pattern : "/" + pattern;
}

public sealed class RouteBuilder
{
    private readonly RouteCollection _collection;
    private readonly string _method;
    private readonly string _pattern;
    private readonly RouteHandler _handler;
    private readonly List<string> _middleware;
    private readonly Dictionary<string, string> _constraints = new(StringComparer.OrdinalIgnoreCase);
    private string? _name;

    internal RouteBuilder(
        RouteCollection collection,
        string method,
        string pattern,
        RouteHandler handler,
        IEnumerable<string>? middleware)
    {
        _collection = collection;
        _method = method;
        _pattern = pattern;
        _handler = handler;
        _middleware = middleware?.ToList() ?? [];
        Register();
    }

    public RouteBuilder Name(string name)
    {
        _name = name;
        Update();
        return this;
    }

    public RouteBuilder Where(string parameter, string constraint)
    {
        _constraints[parameter] = constraint;
        Update();
        return this;
    }

    public RouteBuilder Middleware(params string[] middleware)
    {
        _middleware.AddRange(middleware);
        Update();
        return this;
    }

    private RouteDefinition? _registered;

    private void Register()
    {
        var pattern = ApplyConstraints(_pattern, _constraints);
        _registered = _collection.Add(new RouteDefinition(
            _method,
            pattern,
            _handler,
            _middleware.ToArray(),
            _name,
            new Dictionary<string, string>(_constraints, StringComparer.OrdinalIgnoreCase)));
    }

    private void Update()
    {
        if (_registered is null) return;
        var pattern = ApplyConstraints(_pattern, _constraints);
        var updated = new RouteDefinition(
            _method,
            pattern,
            _handler,
            _middleware.ToArray(),
            _name,
            new Dictionary<string, string>(_constraints, StringComparer.OrdinalIgnoreCase));
        _collection.Update(_registered, updated);
        _registered = updated;
    }

    private static string ApplyConstraints(string pattern, IReadOnlyDictionary<string, string> constraints)
    {
        foreach (var constraint in constraints)
        {
            var parameter = $"{{{constraint.Key}";
            var end = pattern.IndexOf(parameter, StringComparison.Ordinal);
            if (end < 0) continue;

            var close = pattern.IndexOf('}', end);
            if (close < 0) continue;

            var existing = pattern.Substring(end + 1, close - end - 1);
            if (existing.Contains(':')) continue;

            var constraintText = constraint.Value.StartsWith("regex:", StringComparison.OrdinalIgnoreCase)
                ? $"regex({constraint.Value[6..]})"
                : constraint.Value;
            pattern = pattern[..(end + 1)] + existing + ":" + constraintText + pattern[close..];
        }

        return pattern;
    }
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

    public RouteBuilder Get(string pattern, Func<IResult> handler) =>
        Route.Get(Join(pattern), handler, _middleware);

    public RouteBuilder Get(string pattern, Func<Task<IResult>> handler) =>
        Route.Get(Join(pattern), handler, _middleware);

    public RouteBuilder Post(string pattern, Func<IResult> handler) =>
        Route.Post(Join(pattern), handler, _middleware);

    public RouteBuilder Put(string pattern, Func<IResult> handler) =>
        Route.Put(Join(pattern), handler, _middleware);

    public RouteBuilder Patch(string pattern, Func<IResult> handler) =>
        Route.Patch(Join(pattern), handler, _middleware);

    public RouteBuilder Delete(string pattern, Func<IResult> handler) =>
        Route.Delete(Join(pattern), handler, _middleware);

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

    public static IReadOnlyList<RouteDefinition> Routes => Collection.Routes;

    public static RouteBuilder Get(string pattern, Func<IResult> handler,
        IReadOnlyList<string>? middleware = null) =>
        Add("GET", pattern, _ => Task.FromResult(handler()), middleware);

    public static RouteBuilder Get(string pattern, Func<Task<IResult>> handler,
        IReadOnlyList<string>? middleware = null) =>
        Add("GET", pattern, async _ => await handler(), middleware);

    public static RouteBuilder Get(string pattern, Func<HttpContext, IResult> handler,
        IReadOnlyList<string>? middleware = null) =>
        Add("GET", pattern, context => Task.FromResult(handler(context)), middleware);

    public static RouteBuilder Get(string pattern, Func<HttpContext, Task<IResult>> handler,
        IReadOnlyList<string>? middleware = null) =>
        Add("GET", pattern, context => handler(context), middleware);

    public static RouteBuilder Get(string pattern, Func<IServiceProvider, IResult> handler,
        IReadOnlyList<string>? middleware = null) =>
        Add("GET", pattern, context => Task.FromResult(handler(context.RequestServices)), middleware);

    public static RouteBuilder Get(string pattern, Func<string, IResult> handler,
        IReadOnlyList<string>? middleware = null) =>
        Add("GET", pattern, context => BindString(context, handler), middleware);

    public static RouteBuilder Get(string pattern, Func<int, IResult> handler,
        IReadOnlyList<string>? middleware = null) =>
        Add("GET", pattern, context => BindInt(context, handler), middleware);

    public static RouteBuilder Get(string pattern, Func<long, IResult> handler,
        IReadOnlyList<string>? middleware = null) =>
        Add("GET", pattern, context => BindLong(context, handler), middleware);

    public static RouteBuilder Get(string pattern, Func<Guid, IResult> handler,
        IReadOnlyList<string>? middleware = null) =>
        Add("GET", pattern, context => BindGuid(context, handler), middleware);

    public static RouteBuilder Get(string pattern, Func<string, Task<IResult>> handler,
        IReadOnlyList<string>? middleware = null) =>
        Add("GET", pattern, async context => await handler(ReadRouteValue(context, GetParameterName(context))), middleware);

    public static RouteBuilder Get(string pattern, Func<int, Task<IResult>> handler,
        IReadOnlyList<string>? middleware = null) =>
        Add("GET", pattern, async context => await handler(ReadInt(context, GetParameterName(context))), middleware);

    public static RouteBuilder Post(string pattern, Func<IResult> handler,
        IReadOnlyList<string>? middleware = null) =>
        Add("POST", pattern, _ => Task.FromResult(handler()), middleware);

    public static RouteBuilder Put(string pattern, Func<IResult> handler,
        IReadOnlyList<string>? middleware = null) =>
        Add("PUT", pattern, _ => Task.FromResult(handler()), middleware);

    public static RouteBuilder Patch(string pattern, Func<IResult> handler,
        IReadOnlyList<string>? middleware = null) =>
        Add("PATCH", pattern, _ => Task.FromResult(handler()), middleware);

    public static RouteBuilder Delete(string pattern, Func<IResult> handler,
        IReadOnlyList<string>? middleware = null) =>
        Add("DELETE", pattern, _ => Task.FromResult(handler()), middleware);

    public static RouteBuilder Add(string method, string pattern, RouteHandler handler,
        IReadOnlyList<string>? middleware = null)
    {
        var normalized = Normalize(pattern);
        var builder = new RouteBuilder(Collection, method, normalized, handler, middleware);
        return builder;
    }

    public static RouteGroup Group(string prefix, params string[] middleware) =>
        new(prefix, middleware);

    public static void Reset() => Collection.Clear();

    private static Task<IResult> BindString(HttpContext context, Func<string, IResult> handler) =>
        Task.FromResult(handler(ReadRouteValue(context, GetParameterName(context))));

    private static Task<IResult> BindInt(HttpContext context, Func<int, IResult> handler) =>
        Task.FromResult(handler(ReadInt(context, GetParameterName(context))));

    private static Task<IResult> BindLong(HttpContext context, Func<long, IResult> handler) =>
        Task.FromResult(handler(ReadLong(context, GetParameterName(context))));

    private static Task<IResult> BindGuid(HttpContext context, Func<Guid, IResult> handler) =>
        Task.FromResult(handler(ReadGuid(context, GetParameterName(context))));

    private static string GetParameterName(HttpContext context)
    {
        var name = context.Request.RouteValues.Keys.FirstOrDefault();
        if (name is null)
            throw new BadHttpRequestException("Route parameter was not provided.",
                StatusCodes.Status400BadRequest);
        return name;
    }

    private static string ReadRouteValue(HttpContext context, string name)
    {
        if (context.Request.RouteValues.TryGetValue(name, out var raw) && raw is not null)
            return raw.ToString() ?? throw InvalidParameter(name);
        throw InvalidParameter(name);
    }

    private static int ReadInt(HttpContext context, string name)
    {
        var value = ReadRouteValue(context, name);
        if (int.TryParse(value, out var parsed)) return parsed;
        throw new BadHttpRequestException($"Route parameter '{name}' must be an integer.",
            StatusCodes.Status400BadRequest);
    }

    private static long ReadLong(HttpContext context, string name)
    {
        var value = ReadRouteValue(context, name);
        if (long.TryParse(value, out var parsed)) return parsed;
        throw new BadHttpRequestException($"Route parameter '{name}' must be an integer.",
            StatusCodes.Status400BadRequest);
    }

    private static Guid ReadGuid(HttpContext context, string name)
    {
        var value = ReadRouteValue(context, name);
        if (Guid.TryParse(value, out var parsed)) return parsed;
        throw new BadHttpRequestException($"Route parameter '{name}' must be a GUID.",
            StatusCodes.Status400BadRequest);
    }

    private static BadHttpRequestException InvalidParameter(string name) =>
        new($"Route parameter '{name}' was not provided.", StatusCodes.Status400BadRequest);

    private static string Normalize(string pattern) =>
        pattern.StartsWith('/') ? pattern : "/" + pattern;
}
