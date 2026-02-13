using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Naava.Core;
using Naava.Core.Entities;
using Naava.Infrastructure.Context;
using Naava.Infrastructure.Helpers;
using Naava.Infrastructure.UnitOfWork.Interfaces;
//using Naava.Infrastructure.Services.ShardingConnectionService

namespace Naava.Infrastructure.UnitOfWork.Services;

public class NaavaDbContextFactory : INaavaDbContextFactory
{
    private readonly IDbContextFactory<UserDbContext> _userDbContextFactory;
    //private readonly IDbContextFactory<DataContext> _dataContextFactory;

    private readonly IHttpContextAccessor _httpContextAccessor;
    private Tenant tenant;
    private readonly IConfiguration _configuration;

    public NaavaDbContextFactory(IHttpContextAccessor httpContextAccessor,
         IDbContextFactory<UserDbContext> userDbContextFactory,
        IConfiguration configuration)
    {
        _httpContextAccessor = httpContextAccessor;
        tenant = new Tenant();
        _configuration = configuration;
        _userDbContextFactory = userDbContextFactory;
    }

    public DbContext GetContext(ContextType context)
    {

        if (context == ContextType.User)
        {
            Console.WriteLine($"Add factory");
            return _userDbContextFactory.CreateDbContext();

        }
        else
        {
            if (_httpContextAccessor.HttpContext != null)
            {
                tenant.ConnectionString = _httpContextAccessor.HttpContext.User.FindFirst("connectionString")?.Value;
                tenant.Database = _httpContextAccessor.HttpContext.User.FindFirst("database")?.Value;

                var connectionString = new ShardingConnectionStringHelper(_configuration).SetDatabaseInConnectionString(tenant);
                return CreateBusinessContext(connectionString);
            }
            else
            {
                throw new AppException("Tenant does not exist or login again");
            }
        }

    }

    public DbContext CreateBusinessContext(string connectionString)
    {
        var options = new DbContextOptionsBuilder<DataContext>().UseMySQL(connectionString).
                              EnableServiceProviderCaching().
                              EnableThreadSafetyChecks().
                              EnableDetailedErrors().
                              EnableServiceProviderCaching().
                              Options;
        return new DataContext(options);
    }
}
