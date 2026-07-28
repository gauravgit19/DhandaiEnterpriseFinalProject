using DhandaiEnterprise.Data;
using Microsoft.EntityFrameworkCore;
namespace DhandaiEnterprise.Repositories;

public interface IRepository<T> where T : class
{
    IQueryable<T> Query ();
    Task<T?> GetAsync (int id);
    Task AddAsync (T value);
    void Update (T value);
    void Remove (T value);
    Task<int> SaveAsync ();
}
public class Repository<T> (AppDbContext db) : IRepository<T> where T : class
{
    public IQueryable<T> Query ()
    {
        return db.Set<T>();
    }

    public Task<T?> GetAsync (int id)
    {
        return db.Set<T>().FindAsync( id ).AsTask();
    }

    public Task AddAsync (T v)
    {
        return db.Set<T>().AddAsync( v ).AsTask();
    }

    public void Update (T v)
    {
        db.Set<T>().Update( v );
    }

    public void Remove (T v)
    {
        db.Set<T>().Remove( v );
    }

    public Task<int> SaveAsync ()
    {
        return db.SaveChangesAsync();
    }
}