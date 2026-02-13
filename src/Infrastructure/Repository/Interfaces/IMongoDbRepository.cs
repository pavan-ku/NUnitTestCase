
using MongoDB.Driver;
using Naava.Core.Entities;
using Naava.Infrastructure.Specifications.Interfaces;
using System.Linq.Expressions;

namespace Naava.Infrastructure.Repository.Interfaces
{
    public interface IMongoDbRepository<TEntity> where TEntity : EntityBase
    {
        TEntity Insert(TEntity entity, string? connectionString);
        TEntity Update(TEntity entity, string? connectionString);
        Task<bool> UpdateOneAsync(FilterDefinition<TEntity> filterDefinition, UpdateDefinition<TEntity> updateDefinition, string connectionString);
        //Task<List<TEntity>> ExecutePipeline(PipelineDefinition<TEntity, TEntity> pipeline);
        //bool Delete(TEntity entity);
        //  IList<TEntity> SearchFor(Expression<Func<TEntity, bool>> predicate);
        // IList<TEntity> GetAll();
        //TEntity GetById(Guid id);
        Task<List<TEntity>> GetFilteredDataAsync(Expression<Func<TEntity, bool>> filterExpression, string connectionString);
        Task<int> CountAsync(Expression<Func<TEntity, bool>> predicate, string connectionString);
        IQueryable<TEntity> Find(ISpecification<TEntity> specification = null, string? connectionString = null);
    }

}