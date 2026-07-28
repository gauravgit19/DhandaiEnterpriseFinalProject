using DhandaiEnterprise.Data;
using DhandaiEnterprise.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
namespace DhandaiEnterprise.Services;

public interface IAuthService
{
    Task<AppUser?> ValidateAsync (string userName, string password);
}
public class AuthService (AppDbContext db, PasswordHasher<AppUser> hasher) : IAuthService
{
    public async Task<AppUser?> ValidateAsync (string userName, string password)
    {
        var user = await db.AppUsers.SingleOrDefaultAsync( x => x.UserName == userName && x.IsActive );
        if (user == null) return null;
        var result = hasher.VerifyHashedPassword( user, user.PasswordHash, password );
        return result == PasswordVerificationResult.Failed ? null : user;
    }
}