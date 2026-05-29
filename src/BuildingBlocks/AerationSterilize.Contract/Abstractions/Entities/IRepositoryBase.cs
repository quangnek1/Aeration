using System.Linq.Expressions;
using Contracts.Abstractions.Entities.Domains;

namespace Contracts.Abstractions.Entities;
public interface IRepositoryBase<T, TKey> where T : EntityBase<TKey>
{
    Task<T> FindByIdAsync(TKey id, CancellationToken cancellationToken = default, params Expression<Func<T, object>>[] includeProperties);

    Task<T> FindSingleAsync(Expression<Func<T, bool>>? predicate = null, CancellationToken cancellationToken = default, params Expression<Func<T, object>>[] includeProperties);

    IQueryable<T> FindAll(Expression<Func<T, bool>>? predicate = null, params Expression<Func<T, object>>[] includeProperties);
    IQueryable<T> FindAllWithChecking(Expression<Func<T, bool>>? predicate = null, params Expression<Func<T, object>>[] includeProperties);

    void Add(T entity);

    void AddList(IEnumerable<T> entities);

    void Update(T entity);

    void Remove(T entity);

    void RemoveMultiple(IEnumerable<T> entities);
}
