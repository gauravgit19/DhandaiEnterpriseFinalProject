namespace DhandaiEnterprise.Middleware;

public class RequestLoggingMiddleware (RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
{
    public async Task InvokeAsync (HttpContext context)
    {
        var sw = System.Diagnostics.Stopwatch.StartNew();
        try
        {
            await next( context );
        }
        finally
        {
            sw.Stop();
            logger.LogInformation( "HTTP {Method} {Path} => {StatusCode} in {Elapsed}ms TraceId={TraceId}", context.Request.Method, context.Request.Path, context.Response.StatusCode, sw.ElapsedMilliseconds, context.TraceIdentifier );
        }
    }
}