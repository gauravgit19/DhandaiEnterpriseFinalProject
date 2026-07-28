using System.Security.Claims;
using DhandaiEnterprise.Models;
using DhandaiEnterprise.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace DhandaiEnterprise.Controllers;

[AllowAnonymous]
public class AccountController (IAuthService auth) : Controller
{
    [HttpGet]
    public IActionResult Login (string? returnUrl = null)
    {
        return View( new LoginVm { ReturnUrl = returnUrl } );
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login (LoginVm vm)
    {
        if (!ModelState.IsValid)
            return View( vm );
        var user = await auth.ValidateAsync( vm.UserName, vm.Password );
        if (user == null)
        {
            ModelState.AddModelError( "", "Invalid username or password." );
            return View( vm );
        }
        var identity = new ClaimsIdentity(
            new []
            {
        new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
        new Claim(ClaimTypes.Name, user.UserName),
        new Claim(ClaimTypes.Role, user.Role)
            },
            CookieAuthenticationDefaults.AuthenticationScheme
        );
        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal( identity ),
            new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = DateTimeOffset.UtcNow.AddHours( 8 )
            }
        );
        return LocalRedirect(
            Url.IsLocalUrl( vm.ReturnUrl ) ? vm.ReturnUrl! : Url.Action( "Index", "Products" )!
        );

    }
    [Authorize, HttpPost, ValidateAntiForgeryToken] 
    public async Task<IActionResult> Logout () {
        await HttpContext.SignOutAsync( CookieAuthenticationDefaults.AuthenticationScheme ); 
        return RedirectToAction( nameof( Login ) ); 
    }
    [HttpGet]
    public IActionResult AccessDenied () {
        return View(); 
    }
}
