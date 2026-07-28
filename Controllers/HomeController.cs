using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace DhandaiEnterprise.Controllers;

public class HomeController : Controller { 
   
    [AllowAnonymous] 
    public IActionResult Error (string? traceId = null) {
        ViewData [ "TraceId" ] = traceId ?? HttpContext.TraceIdentifier;
        return View();
    } 
}
