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

public class UserRepository<TEntity> : IRepository<TEntity>
    where TEntity : class

{
    private readonly INaavaDbContextFactory _ContextFactory;
    private readonly IHttpContextAccessor _httpContextAccessor;

    private string _errorMessage = string.Empty;

    public UserRepository(INaavaDbContextFactory naavaDbContextFactory, IHttpContextAccessor httpContextAccessor)
    {
        _ContextFactory = naavaDbContextFactory;
        _httpContextAccessor = httpContextAccessor;

    }

    public IQueryable<TEntity>? FindAll()
    {
        using (DbContext Context = _ContextFactory.GetContext(ContextType.User))
        {
            DbSet<TEntity>? _entities = (DbSet<TEntity>?)Context.Set<TEntity>();

            return _entities?.AsQueryable<TEntity>();
        }
    }
    public async Task<TEntity> FindByIdAsync<T>(T id)
    {
        Log.Information($"Find By Id from the User : {id}");
        using (DbContext Context = _ContextFactory.GetContext(ContextType.User))
        {
            DbSet<TEntity> _entities = (DbSet<TEntity>)Context.Set<TEntity>();

            return await _entities.FindAsync(id);
        }
    }


    public async Task<TEntity> AddAsync(TEntity entity)
    {
        Log.Information($"Add the User Entity: {entity}");

        try
        {
            if (entity == null)

                throw new ArgumentNullException("entity");
            using (DbContext Context = _ContextFactory.GetContext(ContextType.User))
            {
                DbSet<TEntity> _entities = (DbSet<TEntity>)Context.Set<TEntity>();

                var result = await _entities.AddAsync(entity);
                Context.Entry(entity).State = EntityState.Added;
                // Log.Information($"Add the User Repository result: {result}");
                UserDbContext userDbContext = Context as UserDbContext;
                userDbContext.httpContextAccessor = _httpContextAccessor;
                await userDbContext.SaveChangesAsync();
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
        Log.Information($"Add Range the User Entity: {entities}");

        try
        {
            if (entities == null)

                throw new ArgumentNullException("entity");
            using (DbContext Context = _ContextFactory.GetContext(ContextType.User))
            {
                DbSet<TEntity> _entities = (DbSet<TEntity>)Context.Set<TEntity>();

                await _entities.AddRangeAsync(entities);
                Context.Entry(entities).State = EntityState.Added;
                UserDbContext userDbContext = Context as UserDbContext;
                userDbContext.httpContextAccessor = _httpContextAccessor;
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
        Log.Information($"Update the User Entity: {entity}");

        try
        {
            if (entity == null)
                throw new ArgumentNullException("entity");
            using (DbContext Context = _ContextFactory.GetContext(ContextType.User))
            {
                DbSet<TEntity> _entities = (DbSet<TEntity>)Context.Set<TEntity>();

                var result = _entities.Update(entity);
                Log.Information($"Update the User Repository to Add the entity: {result}");
                UserDbContext userDbContext = Context as UserDbContext;
                userDbContext.httpContextAccessor = _httpContextAccessor;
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
        Log.Information($"Remove the User Entity: {entity}");

        try
        {
            if (entity == null)
                throw new ArgumentNullException("entity");
            using (DbContext Context = _ContextFactory.GetContext(ContextType.User))
            {
                DbSet<TEntity> _entities = (DbSet<TEntity>)Context.Set<TEntity>();

                var result = _entities.Remove(entity);
                Context.Entry(entity).State = EntityState.Deleted;
                Log.Information($"To Check the result user is Deleted : {result}");
                UserDbContext userDbContext = Context as UserDbContext;
                userDbContext.httpContextAccessor = _httpContextAccessor;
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
        Log.Information($"Remove Range the User Entity: {entities}");
        try
        {
            if (entities == null)
                throw new ArgumentNullException("entity");
            using (DbContext Context = _ContextFactory.GetContext(ContextType.User))
            {
                DbSet<TEntity> _entities = (DbSet<TEntity>)Context.Set<TEntity>();

                _entities.RemoveRange(entities);
                Context.Entry(entities).State = EntityState.Deleted;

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
    public IQueryable<TEntity> Find(ISpecification<TEntity>? specification = null)
    {
        Log.Information($"waiting to apply specification to Find : {specification}");
        return ApplySpecification(specification);
    }
    public async Task<bool> ContainsAsync(ISpecification<TEntity>? specification = null)
    {
        Log.Information($"waiting to apply specification to Contains : {specification}");
        return await CountAsync(specification) > 0 ? true : false;
    }

    public async Task<bool> ContainsAsync(Expression<Func<TEntity, bool>> predicate)
    {
        Log.Information($"waiting to apply predicate to Contains : {predicate}");
        return await CountAsync(predicate) > 0 ? true : false;
    }

    public async Task<int> CountAsync(ISpecification<TEntity>? specification = null)
    {
        Log.Information($"waiting to apply specification Count : {specification}");
        return await ApplySpecification(specification).CountAsync();
    }

    public async Task<int> CountAsync(Expression<Func<TEntity, bool>> predicate)
    {
        Log.Information($"waiting to apply predicate to Count : {predicate}");

        using (DbContext Context = _ContextFactory.GetContext(ContextType.User))
        {
            DbSet<TEntity> _entities = (DbSet<TEntity>)Context.Set<TEntity>();

            return await _entities.Where(predicate).CountAsync();
        }

    }
    private IQueryable<TEntity> ApplySpecification(ISpecification<TEntity>? spec)
    {
        Log.Information($"waiting to apply Specification : {spec}");

        DbContext Context = _ContextFactory.GetContext(ContextType.User);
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

        using (DbContext Context = _ContextFactory.GetContext(ContextType.User))
        {
            DbSet<TEntity> _entities = (DbSet<TEntity>)Context.Set<TEntity>();

            return _entities.Where(predicate);
        }

    }
}
