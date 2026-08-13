using Resturants.Domain.Exceptions;

namespace Resturants.API.Middlewares;

public class ErrorHandlingMiddleware(ILogger<ErrorHandlingMiddleware> logger) : IMiddleware
{
    private readonly ILogger<ErrorHandlingMiddleware> _logger = logger;

    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        try
        {
            await next.Invoke(context);
        }
        catch (NotFoundException notFound)
        {
            context.Response.StatusCode = StatusCodes.Status404NotFound;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsJsonAsync(new { message = notFound.Message });
            logger.LogError(notFound.Message);

        }
        catch (Exception  ex)
        {
           _logger.LogError(ex, ex.Message);
           context.Response.StatusCode = StatusCodes.Status500InternalServerError;
           context.Response.ContentType = "application/json";
           await context.Response.WriteAsJsonAsync(new { message = "Internal Server Error" });
        }
    }
}