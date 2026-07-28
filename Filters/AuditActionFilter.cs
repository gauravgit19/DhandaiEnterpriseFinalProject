using Microsoft.AspNetCore.Mvc.Filters;
namespace DhandaiEnterprise.Filters;

public class AuditActionFilter (ILogger<AuditActionFilter> logger) : IAsyncActionFilter
{
    public async Task OnActionExecutionAsync (ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var started = DateTime.UtcNow;
        var result = await next();
        logger.LogInformation( "ACTION {Controller}/{Action} User={User} Status={Status} ElapsedMs={Elapsed}",
            context.RouteData.Values [ "controller" ], 
            context.RouteData.Values [ "action" ], 
            context.HttpContext.User.Identity?.Name ?? "anonymous",
            context.HttpContext.Response.StatusCode, 
            (DateTime.UtcNow - started).TotalMilliseconds );
    }
}