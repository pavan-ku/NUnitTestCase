using Microsoft.Extensions.Configuration;
using MongoDB.Driver;
using MySql.Data.MySqlClient;
using Naava.Core.Entities;

namespace Naava.Infrastructure.Helpers
{
    public class ShardingConnectionStringHelper
    {
        public readonly IConfiguration _configuration;
        public ShardingConnectionStringHelper(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public string SetDatabaseInConnectionString(Tenant tenant)
        {
            var connectionString = _configuration.GetConnectionString(tenant.ConnectionString);
            var builder = new MySqlConnectionStringBuilder(connectionString);
            builder.Database = tenant.Database;
            return builder.ConnectionString;
        }

        public string SetMongoDatabaseInConnectionString(Tenant tenant)
        {
            var connectionString = _configuration.GetConnectionString("MongoDbConnectionString");
            MongoUrlBuilder builder = new MongoUrlBuilder(connectionString);
            builder.DatabaseName = tenant.Database;
            return builder.ToString();
        }

    }
}
