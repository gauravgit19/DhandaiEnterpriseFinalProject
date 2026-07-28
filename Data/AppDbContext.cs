using DhandaiEnterprise.Models;
using Microsoft.EntityFrameworkCore;
namespace DhandaiEnterprise.Data;

public class AppDbContext (DbContextOptions<AppDbContext> options) : DbContext( options )
{
    public DbSet<AppUser> AppUsers => Set<AppUser>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<DcChallan> DcChallans => Set<DcChallan>();
    public DbSet<DcChallanItem> DcChallanItems => Set<DcChallanItem>();
    protected override void OnModelCreating (ModelBuilder b)
    {
        b.Entity<Product>().Property( x => x.Rate ).HasPrecision( 18, 2 );
        b.Entity<DcChallanItem>().Property( x => x.Quantity ).HasPrecision( 18, 2 );
        b.Entity<AppUser>().HasIndex( x => x.UserName ).IsUnique();
        b.Entity<Product>().HasIndex( x => new {
            x.ProductName,
            x.ProductType,
            x.ProductNo,
            x.PoNo
        } ).IsUnique();
    }
}
public static class SeedData
{
    public static void Initialize (AppDbContext db)
    {
        if (!db.AppUsers.Any())
        {
            var u = new AppUser
            {
                UserName = "admin",
                Role = "Admin"
                
            };
            u.PasswordHash = new Microsoft.AspNetCore.Identity.PasswordHasher<AppUser>().HashPassword( u, "Admin@123" );
            db.AppUsers.Add( u );
            db.SaveChanges();
        }
        if (db.Products.Any()) return;
        db.Products.AddRange(
          new Product
          {
              ProductName = "Example Tool",
              ProductType = "Standard",
              ProductNo = "EX-001",
              HsnCode = "8205",
              PoNo = "PO-001",
              Rate = 100
          },
          new Product
          {
              ProductName = "Example Tool",
              ProductType = "Premium",
              ProductNo = "EX-002",
              HsnCode = "8205",
              PoNo = "PO-002",
              Rate = 150
          } );
        db.SaveChanges();
    }
}