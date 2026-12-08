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
                context.Response.StatusCode = exception.StatusCode;
                if (!context.Response.HasStarted)
                {
                    await context.Response.WriteAsJsonAsync(new
                    {
                        error = exception.Message
                    });
                }
            }
            catch (Exception exception)
            {
                var environment = app.Services.GetService<LaravelSharpEnvironment>();
                if (environment?.IsProduction == true)
                {
                    context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                    await context.Response.WriteAsJsonAsync(new { error = "Internal server error" });
                }
                else
                {
                    throw;
                }

                app.Services.GetRequiredService<ILoggerFactory>()
                    .CreateLogger("LaravelSharp")
                    .LogError(exception, "Unhandled LaravelSharp exception");
            }
        });

        return app;
    }
}
