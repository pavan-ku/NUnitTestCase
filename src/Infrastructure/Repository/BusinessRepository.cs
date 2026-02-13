using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Naava.Core;
using Naava.Infrastructure.Context;
using Naava.Infrastructure.Repository.Interfaces;
using Naava.Infrastructure.Specifications;
using Naava.Infrastructure.Specifications.Interfaces;
using Naava.Infrastructure.UnitOfWork.Interfaces;
using Serilog;
using System.Linq.Expressions;
using EntityState = Microsoft.EntityFrameworkCore.EntityState;


namespace Naava.Infrastructure.Repository;

public class BusinessRepository<TEntity> : IRepository<TEntity>
    where TEntity : class

{

    private readonly INaavaDbContextFactory _ContextFactory;
    private readonly IHttpContextAccessor _httpContextAccessor;

    private string _errorMessage = string.Empty;

    public BusinessRepository(INaavaDbContextFactory naavaDbContextFactory, IHttpContextAccessor httpContextAccessor)

    {
        _ContextFactory = naavaDbContextFactory;
        _httpContextAccessor = httpContextAccessor;

    }

    public IQueryable<TEntity>? FindAll()
    {

        using (DbContext Context = _ContextFactory.GetContext(ContextType.Business))
        {
            DbSet<TEntity>? _entities = (DbSet<TEntity>?)Context.Set<TEntity>();

            return _entities?.AsQueryable<TEntity>();
        }
    }
    public async Task<TEntity> FindByIdAsync<T>(T id)
    {
        Log.Information("Find By Id using Bussiness Repository {@id}", id);
        using (DbContext Context = _ContextFactory.GetContext(ContextType.Business))
        {
            DbSet<TEntity> _entities = (DbSet<TEntity>)Context.Set<TEntity>();


            return await _entities.FindAsync(id);
        }
    }

    public async Task<TEntity> AddAsync(TEntity entity)
    {
        Log.Information("Add the entity using Bussiness Repository {@entity}", entity);
        try
        {
            if (entity == null)

                throw new ArgumentNullException("entity");
            using (DbContext Context = _ContextFactory.GetContext(ContextType.Business))
            {
                DbSet<TEntity> _entities = (DbSet<TEntity>)Context.Set<TEntity>();
                var result = await _entities.AddAsync(entity);
                DataContext dataContext = Context as DataContext;
                dataContext.httpContextAccessor = _httpContextAccessor;
                await dataContext.SaveChangesAsync();
                return entity;
            }


        }
        catch (Exception dbEx)
        {
            throw new AppException(dbEx.Message, dbEx);
        }

    }

    public async Task AddRangeAsync(IEnumerable<TEntity> entities)
    {
        Log.Information("Add Range entities using Bussiness Repository {@entity}", entities);
        try
        {
            if (entities == null)

                throw new ArgumentNullException("entity");
            using (DbContext Context = _ContextFactory.GetContext(ContextType.Business))
            {
                DbSet<TEntity> _entities = (DbSet<TEntity>)Context.Set<TEntity>();

                await _entities.AddRangeAsync(entities);
                Context.Entry(entities).State = EntityState.Added;
                DataContext dataContext = Context as DataContext;
                dataContext.httpContextAccessor = _httpContextAccessor;
                await Context.SaveChangesAsync();

            }

        }
        catch (Exception dbEx)
        {
            throw new AppException(dbEx.Message, dbEx);
        }

    }
    public async Task<bool> UpdateAsync(TEntity entity)
    {
        Log.Information("Update the entity using Bussiness Repository {@entity}", entity);
        try
        {
            if (entity == null)
                throw new ArgumentNullException("entity");
            using (DbContext Context = _ContextFactory.GetContext(ContextType.Business))
            {
                DbSet<TEntity> _entities = (DbSet<TEntity>)Context.Set<TEntity>();
                var result = _entities.Update(entity);
                DataContext? dataContext = Context as DataContext;
                dataContext.httpContextAccessor = _httpContextAccessor;
                return await Context.SaveChangesAsync() > 0;
            }
        }
        catch (Exception dbEx)
        {
            throw new AppException(dbEx.Message, dbEx);
        }

    }

    public async Task<bool> RemoveAsync(TEntity entity)
    {
        Log.Information("Remove the entity using Bussiness Repository {@entity}", entity);
        try
        {
            if (entity == null)
                throw new ArgumentNullException("entity");
            using (DbContext Context = _ContextFactory.GetContext(ContextType.Business))
            {
                DbSet<TEntity> _entities = (DbSet<TEntity>)Context.Set<TEntity>();
                var result = _entities.Remove(entity);
                DataContext dataContext = Context as DataContext;
                dataContext.httpContextAccessor = _httpContextAccessor;
                return await Context.SaveChangesAsync() > 0;
            }
        }
        catch (Exception dbEx)
        {
            throw new AppException(dbEx.Message, dbEx);
        }

    }


    public async Task RemoveRangeAsync(IEnumerable<TEntity> entities)
    {
        Log.Information("Remove Range the entity using Bussiness Repository {@entities}", entities);
        try
        {
            if (entities == null)
                throw new ArgumentNullException("entity");
            using (DbContext Context = _ContextFactory.GetContext(ContextType.Business))
            {
                DbSet<TEntity> _entities = (DbSet<TEntity>)Context.Set<TEntity>();

                _entities.RemoveRange(entities);
                Context.Entry(entities).State = EntityState.Deleted;
                DataContext dataContext = Context as DataContext;
                dataContext.httpContextAccessor = _httpContextAccessor;

                if (await Context.SaveChangesAsync() > 0)
                {

                }
            }

        }
        catch (Exception dbEx)
        {
            throw new AppException(dbEx.Message, dbEx);
        }

    }
    public IQueryable<TEntity> Find(ISpecification<TEntity> specification = null)
    {
        Log.Information($"waiting to apply specification to Find : {specification}");
        return ApplySpecification(specification);
    }
    public async Task<bool> ContainsAsync(ISpecification<TEntity> specification = null)
    {
        Log.Information($"waiting to apply specification to Contains : {specification}");
        return await CountAsync(specification) > 0 ? true : false;
    }

    public async Task<bool> ContainsAsync(Expression<Func<TEntity, bool>> predicate)
    {
        Log.Information($"waiting to apply predicate to Contains : {predicate}");
        return await CountAsync(predicate) > 0 ? true : false;
    }

    public async Task<int> CountAsync(ISpecification<TEntity> specification = null)
    {
        Log.Information($"waiting to apply specification Count : {specification}");
        return await ApplySpecification(specification).CountAsync();
    }

    public async Task<int> CountAsync(Expression<Func<TEntity, bool>> predicate)
    {
        Log.Information($"waiting to apply predicate to Count : {predicate}");
        using (DbContext Context = _ContextFactory.GetContext(ContextType.Business))
        {
            DbSet<TEntity> _entities = (DbSet<TEntity>)Context.Set<TEntity>();

            return await _entities.Where(predicate).CountAsync();
        }

    }
    private IQueryable<TEntity> ApplySpecification(ISpecification<TEntity> spec)
    {
        Log.Information($"waiting to apply Specification : {spec}");
        DbContext Context = _ContextFactory.GetContext(ContextType.Business);
        {
            DbSet<TEntity> _entities = (DbSet<TEntity>)Context.Set<TEntity>();

            var query = SpecificationEvaluator<TEntity>.GetQuery(_entities.AsQueryable(), spec);
            Console.WriteLine(query.FirstOrDefault());
            return query;
        }


    }

    public IQueryable<TEntity> Find(Expression<Func<TEntity, bool>> predicate)
    {
        Log.Information($"waiting to apply predicate to Find : {predicate}");
        using (DbContext Context = _ContextFactory.GetContext(ContextType.Business))
        {
            DbSet<TEntity> _entities = (DbSet<TEntity>)Context.Set<TEntity>();

            return _entities.Where(predicate);
        }

    }
}
