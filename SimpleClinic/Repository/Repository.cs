using Microsoft.EntityFrameworkCore;
using SimpleClinic.Data;
using System.Linq.Expressions;

public class Repository<T> : IRepository<T> where T : class
{
    private readonly AppDbContext _dbContext;

    public Repository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<T> AddOneAsync(T item)
    {
        await _dbContext.AddAsync(item);
        //await _dbContext.SaveChangesAsync();
        return item;
    }

    public async Task UpdateOneAsync(T item)
    {
        _dbContext.Update(item);
        //await _dbContext.SaveChangesAsync();
    }

    public async Task DeleteOneAsync(T item)
    {
        _dbContext.Remove(item);
        //await _dbContext.SaveChangesAsync();
    }

    public async Task<IEnumerable<T>> FindAllAsync()
    {
        return await _dbContext.Set<T>().ToListAsync();
    }

    public async Task<IEnumerable<T>> FindAllAsync(params string[] agers)
    {
        IQueryable<T> query = _dbContext.Set<T>();
        foreach (var ager in agers)
        {
            query = query.Include(ager);
        }
        return await query.ToListAsync();
    }

    public async Task<T?> FindByIDAsync(int itemId)
    {
        return await _dbContext.Set<T>().FindAsync(itemId);
    }
   
    public async Task<T?> SelectOneAsync(Expression<Func<T, bool>> expression)
    {
        return await _dbContext.Set<T>().FirstOrDefaultAsync(expression);
    }

    public async Task<IEnumerable<T>> SelectListAsync(Expression<Func<T, bool>> expression, params string[] agers)
    {
        IQueryable<T> query = _dbContext.Set<T>().Where(expression);
        foreach (var ager in agers)
        {
            query = query.Include(ager);
        }
        return await query.ToListAsync();
    }

    public async Task<T?> SelectOneAsync(Expression<Func<T, bool>> expression, params string[] agers)
    {
        var query = _dbContext.Set<T>().Where(expression);

        foreach (var ager in agers)
        {
            query = query.Include(ager);
        }

        return await query.FirstOrDefaultAsync();
    }

    public async Task DeleteRangeAsync(IEnumerable<T> entities)
    {
        _dbContext.RemoveRange(entities);
    }
}
