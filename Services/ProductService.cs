using DhandaiEnterprise.Models;
using DhandaiEnterprise.Repositories;
using Microsoft.EntityFrameworkCore;
namespace DhandaiEnterprise.Services;

public interface IProductService
{
    Task<List<Product>> All ();
    Task<Product?> Get (int id);
    Task Save (Product p);
    Task Delete (int id);
    Task<ProductOptionsVm> Options (string? name = null, string? type = null);
}
public class ProductService (IRepository<Product> repo) : IProductService
{
    public Task<List<Product>> All ()
    {
        return repo.Query().OrderBy( x => x.ProductName ).
            ThenBy( x => x.ProductType ).
            ToListAsync();
    }

    public Task<Product?> Get (int id)
    {
        return repo.GetAsync( id );
    }

    public async Task Save (Product p)
    {
        if (p.Id == 0)
        {
            await repo.AddAsync( p );
        }
        else repo.Update( p );
        await repo.SaveAsync();
    }
    public async Task Delete (int id)
    {
        var p = await repo.GetAsync( id );
        if (p != null)
        {
            repo.Remove( p );
            await repo.SaveAsync();
        }
    }
    public async Task<ProductOptionsVm> Options (string? name = null, string? type = null)
    {
        var q = repo.Query();
        var names = await q.
            Select( x => x.ProductName ).
            Distinct().
            OrderBy( x => x ).
            ToListAsync();
        if (!string.IsNullOrWhiteSpace( name ))
        {
            q = q.Where( x => x.ProductName == name );
        }
        var types = await q.
            Select( x => x.ProductType ).
            Distinct().
            OrderBy( x => x ).
            ToListAsync();
        if (!string.IsNullOrWhiteSpace( type ))
        {
            q = q.Where( x => x.ProductType == type );
        }

        return new()
        {
            Names = names,
            Types = types,
            Products = await q.OrderBy( x => x.ProductNo ).ToListAsync()
        };
    }
}