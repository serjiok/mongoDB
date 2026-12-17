using System.Linq.Expressions;

namespace Lab5.Database.Interfaces;

public interface IRead<TKey, T>
{
    /// <summary>
    /// Read data
    /// </summary>
    /// <param name="predicate"></param>
    /// <returns></returns>
    IQueryable<T> Read(Expression<Func<T, bool>>? predicate = null);
}
