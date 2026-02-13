//// Copyright (c) 2022 Jon P Smith, GitHub: JonPSmith, web: http://www.thereformedprogrammer.net/
//// Licensed under MIT license. See License.txt in the project root for license information.


//using Microsoft.EntityFrameworkCore;
//using Microsoft.Extensions.Configuration;
//using Microsoft.Extensions.DependencyInjection;
//using Naava.Application.DTO.Admin;
//using Naava.Infrastructure.Context;

//namespace Naava.Application.Helpers
//{
//    public static class StartupExtensions
//    {
//        private static IAuthTenantAdminService _authTenantAdmin;
//        public const string ShardingSingleDbContextHistoryName = "MigrationsTable";

//        public static void RegisterNaavaApplicationServices(this IServiceCollection services, IConfiguration configuration)
//        {
//            services.AddDbContext<DataContext>(options =>
//         options.UseSqlServer(
//            configuration.GetConnectionString("WestCoastServer"), dbOptions =>
//             dbOptions.MigrationsHistoryTable(ShardingSingleDbContextHistoryName)));

//            try
//            {
//                _authTenantAdmin = services.BuildServiceProvider().GetRequiredService<IAuthTenantAdminService>();
//                IShardingConnections shardingConnections = services.BuildServiceProvider().GetRequiredService<IShardingConnections>();

//                var tenantList = ShardingSingleLevelTenantDto.TurnIntoDisplayFormat(_authTenantAdmin.QueryTenants())
//                   .OrderBy(x => x.TenantName)
//                   .ToListAsync();
//                tenantList.Wait();
//                foreach (var tenant in tenantList.Result)
//                {

//                    var connection = shardingConnections.FormConnectionString(tenant.ConnectionName);


//                    var dbContextOptions = new DbContextOptionsBuilder<DataContext>()
//            .UseSqlServer(connection, dbOptions => dbOptions.MigrationsHistoryTable("Name"))
//            .Options;

//                    using (var dbContext = new DataContext(dbContextOptions, null))
//                    {
//                        if (dbContext.Database.IsInMemory())
//                        {
//                            dbContext.Database.EnsureCreatedAsync().Wait();
//                        }
//                        else
//                        {
//                            dbContext.Database.MigrateAsync().Wait();
//                            dbContext.SeedData();
//                        }
//                    }
//                }
//            }
//            catch (Exception ex)
//            {

//            }

//        }

//    }

//}

