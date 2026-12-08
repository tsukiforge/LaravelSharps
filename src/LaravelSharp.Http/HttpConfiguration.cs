using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

namespace LaravelSharp;

public sealed class LaravelSharpHttpOptions
{
    public bool AddSecurityHeaders { get; set; } = true;
}

public static class LaravelSharpHttpExtensions
{
    public static IServiceCollection AddLaravelSharpHttp(
        this IServiceCollection services,
        Action<LaravelSharpHttpOptions>? configure = null)
    {
        var options = new LaravelSharpHttpOptions();
        configure?.Invoke(options);
        services.AddSingleton(options);
        services.AddHttpContextAccessor();
        return services;
    }

    public static IApplicationBuilder UseLaravelSharpHttp(this IApplicationBuilder app)
    {
        var options = app.ApplicationServices.GetRequiredService<LaravelSharpHttpOptions>();
        if (options.AddSecurityHeaders)
        {
            app.Use(async (context, next) =>
            {
                context.Response.Headers["X-Content-Type-Options"] = "nosniff";
                context.Response.Headers["X-Frame-Options"] = "DENY";
                context.Response.Headers["Referrer-Policy"] = "no-referrer";
                await next(context);
            });
        }

        app.Use(async (context, next) =>
        {
            await next(context);
            if (context.Response.HasStarted) return;

            if (context.Response.StatusCode == StatusCodes.Status404NotFound)
            {
                context.Response.ContentType = "application/json";
                await context.Response.WriteAsJsonAsync(new { error = "Not found" });
            }
            else if (context.Response.StatusCode == StatusCodes.Status405MethodNotAllowed)
            {
                context.Response.ContentType = "application/json";
                await context.Response.WriteAsJsonAsync(new { error = "Method not allowed" });
            }
        });

        return app;
    }
}
