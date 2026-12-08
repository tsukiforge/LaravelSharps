using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace LaravelSharp;

public sealed class LaravelSharpEnvironment
{
    public LaravelSharpEnvironment(IHostEnvironment environment)
    {
        EnvironmentName = environment.EnvironmentName;
        IsProduction = environment.IsProduction();
    }

    public string EnvironmentName { get; }
    public bool IsProduction { get; }
}

public static class LaravelSharpCoreExtensions
{
    public static IServiceCollection AddLaravelSharp(
        this IServiceCollection services,
        IHostEnvironment? environment = null)
    {
        if (environment is not null)
        {
            services.AddSingleton(new LaravelSharpEnvironment(environment));
        }

        return services;
    }

    public static WebApplication UseLaravelSharp(
        this WebApplication app,
        Action<IApplicationBuilder>? configure = null)
    {
        configure?.Invoke(app);

        app.Use(async (context, next) =>
        {
            try
            {
                await next(context);
            }
            catch (BadHttpRequestException exception)
            {
                if (!context.Response.HasStarted)
                {
                    context.Response.StatusCode = exception.StatusCode;
                    await context.Response.WriteAsJsonAsync(new
                    {
                        error = exception.Message
                    });
                }
                else
                {
                    app.Services.GetRequiredService<ILoggerFactory>()
                        .CreateLogger("LaravelSharp")
                        .LogWarning(exception, "Bad HTTP request occurred after the response started");
                }
            }
            catch (Exception exception)
            {
                var environment = app.Services.GetService<LaravelSharpEnvironment>();
                if (!context.Response.HasStarted)
                {
                    if (environment?.IsProduction == true)
                    {
                        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                        await context.Response.WriteAsJsonAsync(new { error = "Internal server error" });
                    }
                    else
                    {
                        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                        await context.Response.WriteAsJsonAsync(new
                        {
                            error = exception.Message
                        });
                    }
                }
                else
                {
                    app.Services.GetRequiredService<ILoggerFactory>()
                        .CreateLogger("LaravelSharp")
                        .LogError(exception, "Unhandled exception occurred after the response started");
                }

                app.Services.GetRequiredService<ILoggerFactory>()
                    .CreateLogger("LaravelSharp")
                    .LogError(exception, "Unhandled LaravelSharp exception");
            }
        });

        return app;
    }
}
