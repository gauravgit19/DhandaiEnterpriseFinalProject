using System.Text.Json;
namespace DhandaiEnterprise.Middleware;

public class GlobalExceptionMiddleware (RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger, IHostEnvironment env)
{
    public async Task InvokeAsync (HttpContext context)
    {
        try
        {
            await next( context );
        }
        catch (Exception ex)
        {
            logger.LogError( ex, "Unhandled exception. TraceId={TraceId}", context.TraceIdentifier );
            if (context.Response.HasStarted) throw;
            context.Response.StatusCode = 500;
            if (context.Request.Path.StartsWithSegments( "/api" ))
            {
                context.Response.ContentType = "application/json";
                await context.Response.WriteAsync( JsonSerializer.Serialize( new
                {
                    message = "An unexpected error occurred.",
                    traceId = context.TraceIdentifier,
                    detail = env.IsDevelopment() ? ex.Message : null
                } ) );
            }
            else
            {
                context.Response.Redirect( "/Home/Error?traceId=" + Uri.EscapeDataString( context.TraceIdentifier ) );
            }
        }
    }
}