using System.Linq.Expressions;

public interface IRepository<T> where T : class
{
    Task<T> AddOneAsync(T item);
    Task UpdateOneAsync(T item);
    Task DeleteOneAsync(T item);

    Task<T?> FindByIDAsync(int itemId);
    Task<IEnumerable<T>> FindAllAsync();
    Task<IEnumerable<T>> FindAllAsync(params string[] agers);
    Task<T?> SelectOneAsync(Expression<Func<T, bool>> expression);
    Task<T?> SelectOneAsync(Expression<Func<T, bool>> expression, params string[] agers);
    Task<IEnumerable<T>> SelectListAsync(Expression<Func<T, bool>> expression, params string[] agers);
    Task DeleteRangeAsync(IEnumerable<T> entities);
}
