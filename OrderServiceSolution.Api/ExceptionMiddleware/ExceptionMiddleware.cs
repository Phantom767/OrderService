namespace OrderServiceSolution.Api.ExceptionMiddleware;

using System.Net;
using AutoMapper;
using Npgsql;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;

    /// <summary>
    /// Initializes a new instance of the <see cref="ExceptionMiddleware"/> class.
    /// </summary>
    /// <param name="next">.</param>
    public ExceptionMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    /// <summary>
    ///
    /// </summary>
    /// <param name="httpContext">.</param>
    /// <returns>A <see cref="Task"/> representing the result of the asynchronous operation.</returns>
    public async Task InvokeAsync(HttpContext httpContext)
    {
        try
        {
            await _next(httpContext);
        }
        catch (System.Exception ex)
        {
            await HandleExceptionAsync(httpContext, ex);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, System.Exception exception)
    {
        context.Response.ContentType = "application/json";

        var statusCode = (int)HttpStatusCode.InternalServerError;
        var message = "Произошла внутренняя ошибка сервера.";

        // Обработка конкретных типов ошибок
        if (exception is AutoMapperMappingException)
        {
            statusCode = (int)HttpStatusCode.InternalServerError;
            message = "Ошибка конфигурации маппера: " + exception.Message;
        }
        else if (exception.InnerException is PostgresException pgEx && pgEx.SqlState == "23505")
        {
            statusCode = (int)HttpStatusCode.Conflict;
            message = "Запись с такими данными уже существует (нарушение уникальности).";
        }

        context.Response.StatusCode = statusCode;

        return context.Response.WriteAsJsonAsync(new
        {
            StatusCode = statusCode,
            Message = message,
            Detail = exception.Message
        });
    }
}