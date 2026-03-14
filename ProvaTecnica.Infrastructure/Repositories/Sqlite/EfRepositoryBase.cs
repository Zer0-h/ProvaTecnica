using Microsoft.EntityFrameworkCore;
using ProvaTecnica.Infrastructure.Persistence;

namespace ProvaTecnica.Infrastructure.Repositories.Sqlite;

public abstract class EfRepositoryBase<T> where T : class
{
    protected readonly AppDbContext Db;

    protected EfRepositoryBase(AppDbContext db)
    {
        Db = db;
    }

    public async Task<IEnumerable<T>> GetAllAsync(CancellationToken ct = default)
    {
        return await Db.Set<T>().ToListAsync(ct);
    }

    public async Task<T?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        return await Db.Set<T>().FindAsync([id], ct);
    }

    public async Task<T> AddAsync(T entity, CancellationToken ct = default)
    {
        Db.Set<T>().Add(entity);
        await Db.SaveChangesAsync(ct);
        return entity;
    }

    public async Task<T> UpdateAsync(T entity, CancellationToken ct = default)
    {
        Db.Set<T>().Update(entity);
        await Db.SaveChangesAsync(ct);
        return entity;
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var entity = await Db.Set<T>().FindAsync([id], ct);
        if (entity is null) return;
        Db.Set<T>().Remove(entity);
        await Db.SaveChangesAsync(ct);
    }
}