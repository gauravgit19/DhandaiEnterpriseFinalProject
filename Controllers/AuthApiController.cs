using DhandaiEnterprise.Models;
using DhandaiEnterprise.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace DhandaiEnterprise.Controllers;

[ApiController, Route( "api/auth" ), AllowAnonymous]
public class AuthApiController (IAuthService auth, IJwtTokenService jwt) : ControllerBase
{
    [HttpPost( "token" )] 
    public async Task<IActionResult> Token (TokenRequest request) { 
        
        var user = await auth.ValidateAsync( request.UserName, request.Password );
        return user == null ? Unauthorized( new { message = "Invalid username or password." } ) : 
            Ok(
            new { accessToken = jwt.Create( user ), tokenType = "Bearer" } ); 
    }
}
