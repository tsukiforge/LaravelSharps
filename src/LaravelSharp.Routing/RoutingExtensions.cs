using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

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
                    var result = await InvokeHandlerAsync(route.Handler, context);
                    await result.ExecuteAsync(context);
                });

            builder.WithName(route.Name ?? $"{route.Method}_{route.Pattern}");
        }

        return endpoints;
    }

    private static async Task<IResult> InvokeHandlerAsync(Delegate handler, HttpContext context)
    {
        var parameters = handler.Method.GetParameters();
        var values = new object?[parameters.Length];

        for (var i = 0; i < parameters.Length; i++)
        {
            var parameter = parameters[i];
            if (!context.Request.RouteValues.TryGetValue(parameter.Name ?? string.Empty, out var raw))
            {
                throw new BadHttpRequestException(
                    $"Route parameter '{parameter.Name}' was not provided.",
                    StatusCodes.Status400BadRequest);
            }

            values[i] = ConvertRouteValue(raw?.ToString(), parameter.ParameterType);
        }

        var result = handler.DynamicInvoke(values);
        if (result is Task<IResult> taskResult)
        {
            return await taskResult;
        }

        if (result is Task task)
        {
            await task;
            return Results.Empty;
        }

        return result switch
        {
            IResult response => response,
            null => Results.Empty,
            _ => Results.Json(result)
        };
    }

    private static object? ConvertRouteValue(string? value, Type targetType)
    {
        if (targetType == typeof(string)) return value;

        if (value is null)
        {
            throw new BadHttpRequestException("Route parameter value cannot be null.",
                StatusCodes.Status400BadRequest);
        }

        try
        {
            return targetType == typeof(int)
                ? int.Parse(value)
                : targetType == typeof(long)
                    ? long.Parse(value)
                    : targetType == typeof(Guid)
                        ? Guid.Parse(value)
                        : System.Convert.ChangeType(value, targetType);
        }
        catch (Exception exception) when (
            exception is FormatException or OverflowException or InvalidCastException)
        {
            throw new BadHttpRequestException(
                $"Route parameter '{value}' could not be converted to {targetType.Name}.",
                StatusCodes.Status400BadRequest);
        }
    }
}
