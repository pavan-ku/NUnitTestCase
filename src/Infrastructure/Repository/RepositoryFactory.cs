using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Naava.Common;
using Naava.Infrastructure.Repository.Interfaces;
using Naava.Infrastructure.UnitOfWork.Interfaces;
using Serilog;

namespace Naava.Infrastructure.Repository;

public class RepositoryFactory : IRepositoryFactory
{

    private readonly INaavaDbContextFactory _naavaDbContextFactory;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ILogger<RepositoryFactory> _logger;


    public RepositoryFactory(INaavaDbContextFactory naavaDbContextFactory, IHttpContextAccessor httpContextAccessor,
        ILogger<RepositoryFactory> logger)
    {
        _naavaDbContextFactory = naavaDbContextFactory;
        _httpContextAccessor = httpContextAccessor;

    }

    public IRepository<T> GetRepository<T>() where T : class
    {
        IRepository<T>? repository = null;

        using (DbContext userContext = _naavaDbContextFactory.GetContext(ContextType.User))
        {

            if (userContext.Model.GetEntityTypes().Where(x => x.ClrType.FullName == typeof(T).FullName).ToList().IsNullOrAny())
            {
                repository = new UserRepository<T>(_naavaDbContextFactory, _httpContextAccessor);

                Log.Information($"Get the Repository using User Context: {repository}");
            }
        }
        if (repository == null)
            using (DbContext Context = _naavaDbContextFactory.GetContext(ContextType.Business))
            {

                if (Context.Model.GetEntityTypes().Where(x => x.ClrType.FullName == typeof(T).FullName).ToList().IsNullOrAny())
                {
                    repository = new BusinessRepository<T>(_naavaDbContextFactory, _httpContextAccessor);
                    Log.Information($"Get the Repository using Business Repository: {repository}");
                }

            }
        return repository;


    }


}
