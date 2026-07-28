using System.Text;
using DhandaiEnterprise.Data;
using DhandaiEnterprise.Filters;
using DhandaiEnterprise.Logging;
using DhandaiEnterprise.Middleware;
using DhandaiEnterprise.Models;
using DhandaiEnterprise.Repositories;
using DhandaiEnterprise.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;


var builder = WebApplication.CreateBuilder( args );
builder.Logging.AddProvider(
    new FileLoggerProvider( Path.Combine( builder.Environment.ContentRootPath, "Logs" ) )
);
builder.Services.AddScoped<AuditActionFilter>();
builder.Services.AddControllersWithViews( o => 
o.Filters.AddService<AuditActionFilter>() 
);
var provider = builder.Configuration [ "DatabaseProvider" ] ?? "Sqlite";
if (provider.Equals( "SqlServer", StringComparison.OrdinalIgnoreCase ))
    builder.Services.AddDbContext<AppDbContext>(
        o => o.UseSqlServer( builder.Configuration.GetConnectionString( "SqlServer" ) )
    );
else
    builder.Services.AddDbContext<AppDbContext>(
        o => o.UseSqlite( builder.Configuration.GetConnectionString( "Sqlite" ) )
    );
builder.Services.AddScoped( typeof( IRepository<> ), typeof( Repository<> ) );
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IDcChallanService, DcChallanService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();
builder.Services.AddScoped<PasswordHasher<AppUser>>();
var jwtKey =
    builder.Configuration [ "Jwt:Key" ] ?? throw new InvalidOperationException( "Jwt:Key missing" );
builder.Services
    .AddAuthentication(
        o =>
        {
            o.DefaultScheme = "Smart";
            o.DefaultChallengeScheme = "Smart";
        }
    )
    .AddPolicyScheme(
        "Smart",
        "Cookie or JWT",
        o =>
            o.ForwardDefaultSelector = c =>
                c.Request.Path.StartsWithSegments( "/api" )
                    ? JwtBearerDefaults.AuthenticationScheme
                    : CookieAuthenticationDefaults.AuthenticationScheme
    )
    .AddCookie(
        CookieAuthenticationDefaults.AuthenticationScheme,
        o =>
        {
            o.LoginPath = "/Account/Login";
            o.AccessDeniedPath = "/Account/AccessDenied";
        }
    )
    .AddJwtBearer(
        JwtBearerDefaults.AuthenticationScheme,
        o =>
            o.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = builder.Configuration [ "Jwt:Issuer" ],
                ValidAudience = builder.Configuration [ "Jwt:Audience" ],
                IssuerSigningKey = new SymmetricSecurityKey( Encoding.UTF8.GetBytes( jwtKey ) ),
                ClockSkew = TimeSpan.FromMinutes( 1 )
            }
    );
builder.Services.AddAuthorization(
    o => o.FallbackPolicy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build()
);
var origins =
    builder.Configuration.GetSection( "Cors:AllowedOrigins" ).Get<string []>()
    ?? Array.Empty<string>();
builder.Services.AddCors(
    o =>
        o.AddPolicy(
            "ConfiguredOrigins",
            p => p.WithOrigins( origins ).AllowAnyHeader().AllowAnyMethod().AllowCredentials()
        )
);
var app = builder.Build();
app.UseMiddleware<GlobalExceptionMiddleware>();
if (!app.Environment.IsDevelopment())
    app.UseHsts();
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseCors( "ConfiguredOrigins" );
app.UseAuthentication();
app.UseAuthorization();
app.UseMiddleware<RequestLoggingMiddleware>();
app.MapControllers();
app.MapControllerRoute( name: "default", pattern: "{controller=Products}/{action=Index}/{id?}" );
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
    SeedData.Initialize( db );
}
app.Run();
