using Microsoft.EntityFrameworkCore;

public interface IRepository<T> where T : BaseEntity
{
    Task<(List<T> Items, int Total)> GetPagedAsync(int page, int pageSize);
    Task<T?> GetByIdAsync(int id);
    Task AddAsync(T entity);
    void Delete(T entity);
}

public class Repository<T>(AppDbContext db) : IRepository<T> where T : BaseEntity
{
    public async Task<(List<T> Items, int Total)> GetPagedAsync(int page, int pageSize)
    {
        var q = db.Set<T>().AsNoTracking();
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.Id).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return (items, total);
    }
    public Task<T?> GetByIdAsync(int id) => db.Set<T>().FirstOrDefaultAsync(x => x.Id == id);
    public async Task AddAsync(T entity) => await db.Set<T>().AddAsync(entity);
    public void Delete(T entity) => db.Set<T>().Remove(entity);
}

public interface IUnitOfWork
{
    IRepository<T> Repo<T>() where T : BaseEntity;
    Task<bool> AnyAsync<T>(int id) where T : BaseEntity;
    Task<int> SaveAsync();
}

public class UnitOfWork(AppDbContext db) : IUnitOfWork
{
    public IRepository<T> Repo<T>() where T : BaseEntity => new Repository<T>(db);
    public Task<bool> AnyAsync<T>(int id) where T : BaseEntity => db.Set<T>().AnyAsync(x => x.Id == id);
    public Task<int> SaveAsync() => db.SaveChangesAsync();
}
