using Microsoft.AspNetCore.Http;

namespace LaravelSharp;

public sealed class LaravelRequest
{
    private readonly HttpContext _context;

    public LaravelRequest(HttpContext context)
    {
        _context = context;
    }

    public HttpContext Context => _context;
    public string Method => _context.Request.Method;
    public string Path => _context.Request.Path.Value ?? "/";
    public IQueryCollection Query => _context.Request.Query;
    public IHeaderDictionary Headers => _context.Request.Headers;
    public IFormCollection? Form => _context.Request.HasFormContentType
        ? _context.Request.Form
        : null;

    public string? Header(string name) => _context.Request.Headers.TryGetValue(name, out var value)
        ? value.ToString()
        : null;

    public string? QueryValue(string name) => _context.Request.Query.TryGetValue(name, out var value)
        ? value.ToString()
        : null;
}

public sealed class LaravelResponse
{
    private readonly HttpContext _context;

    public LaravelResponse(HttpContext context)
    {
        _context = context;
    }

    public IResponseCookies Cookies => _context.Response.Cookies;
}

public static class Response
{
    public static IResult Json(object? value, int statusCode = StatusCodes.Status200OK) =>
        Results.Json(value, statusCode: statusCode);

    public static IResult Text(string value, int statusCode = StatusCodes.Status200OK) =>
        Results.Text(value, statusCode: statusCode);

    public static IResult Redirect(string location, bool permanent = false) =>
        permanent
            ? Results.Redirect(location, permanent: true)
            : Results.Redirect(location);

    public static IResult Html(string html, int statusCode = StatusCodes.Status200OK) =>
        Results.Content(html, "text/html; charset=utf-8", null, statusCode);

    public static IResult Status(int statusCode) => Results.StatusCode(statusCode);
}
