using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using DhandaiEnterprise.Models;
using Microsoft.IdentityModel.Tokens;
namespace DhandaiEnterprise.Services;

public interface IJwtTokenService
{
    string Create (AppUser user);
}
public class JwtTokenService (IConfiguration config) : IJwtTokenService
{
    public string Create (AppUser user)
    {
        var key = config [ "Jwt:Key" ] ??
          throw new InvalidOperationException( "Jwt:Key is missing." );
        var claims = new [] {
      new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()), new Claim(ClaimTypes.Name, user.UserName), new Claim(ClaimTypes.Role, user.Role), new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
    };
        var token = new JwtSecurityToken( config [ "Jwt:Issuer" ], config [ "Jwt:Audience" ], claims, expires: DateTime.UtcNow.AddMinutes( config.GetValue<int>( "Jwt:ExpiryMinutes", 60 ) ), signingCredentials: new SigningCredentials( new SymmetricSecurityKey( Encoding.UTF8.GetBytes( key ) ), SecurityAlgorithms.HmacSha256 ) );
        return new JwtSecurityTokenHandler().WriteToken( token );
    }
}