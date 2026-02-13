using Naava.Infrastructure.Specifications.Interfaces;

using System.Linq.Expressions;

namespace Naava.Infrastructure.Repository.Interfaces
{
    public interface IRepository<TEntity>
        where TEntity : class
    {

        IQueryable<TEntity>? FindAll();
        Task<TEntity> FindByIdAsync<T>(T id);
        Task<bool> UpdateAsync(TEntity entity);
        Task<TEntity> AddAsync(TEntity entity);
        Task AddRangeAsync(IEnumerable<TEntity> entities);
        Task<bool> RemoveAsync(TEntity entity);
        Task RemoveRangeAsync(IEnumerable<TEntity> entities);
        IQueryable<TEntity> Find(ISpecification<TEntity> specification = null);
        IQueryable<TEntity> Find(Expression<Func<TEntity, bool>> predicate);

        Task<bool> ContainsAsync(ISpecification<TEntity> specification = null);
        Task<bool> ContainsAsync(Expression<Func<TEntity, bool>> predicate);
        Task<int> CountAsync(ISpecification<TEntity> specification = null);
        Task<int> CountAsync(Expression<Func<TEntity, bool>> predicate);

    }
}
