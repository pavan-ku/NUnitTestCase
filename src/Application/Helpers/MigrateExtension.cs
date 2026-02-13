using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Naava.Application.DTO.Role;
using Naava.Application.DTO.User;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.Core;
using Naava.Core.Entities;
using Naava.Infrastructure.Context;
using System.Diagnostics;

namespace Naava.Application.Helpers
{
    public static class MigrateExtension
    {
        private static IRoleService _roleManager;
        private static ITenantService _tenantService;
        private static IUserService _UserService;
        private static IMapper _mapper;

        public static async Task ApplyMigration(this IServiceProvider serviceProvider)
        {
            try
            {
                _tenantService = serviceProvider.GetRequiredService<ITenantService>();
                _roleManager = serviceProvider.GetRequiredService<IRoleService>();
                _UserService = serviceProvider.GetRequiredService<IUserService>();
                _mapper = serviceProvider.GetRequiredService<IMapper>();

                {
                    Stopwatch st = new Stopwatch();
                    st.Start();
                    UserDbContext userDbContext = serviceProvider.GetService<IDbContextFactory<UserDbContext>>().CreateDbContext();
                    userDbContext.Database.Migrate();
                    st.Stop();
                    Console.WriteLine($"User db migrate time taken: {st.ElapsedMilliseconds}");
                    st.Reset();
                    st.Start();
                    AddTenants().Wait();
                    st.Stop();
                    Console.WriteLine($"Add tenants time taken: {st.ElapsedMilliseconds}");
                    st.Reset();
                    st.Start();
                    AddRoles().Wait();
                    st.Stop();
                    Console.WriteLine($"Add roles time taken:{st.ElapsedMilliseconds}");
                    st.Reset();
                    st.Start();
                    Console.WriteLine($"Add users");
                    AddUsers().Wait();
                    st.Stop();
                    Console.WriteLine($"Add users time taken: {st.ElapsedMilliseconds}");
                    st.Reset();
                    st.Start();
                    userDbContext?.SeedData();
                    st.Stop();
                    Console.WriteLine($"User db seed data time taken:{st.ElapsedMilliseconds}");
                }

                var result = await _tenantService.GetAsync();
                var tenantList = _mapper.Map<List<Tenant>>(result.Entity);
                foreach (var tenant in tenantList)
                {
                    await _tenantService.CreateDbAsync(tenant);
                }
            }
            catch (Exception ex)
            {
                throw new AppException(ex.Message, ex);
            }
        }

        private static async Task AddTenants()
        {
            var result = await _tenantService.GetAsync(null);
            var tenantList = (List<Tenant>?)result.Entity;
            if (!tenantList.IsNullOrAny())
            {

                var tenantRequest = SetUpData.TenantDefinition;
                tenantRequest.IsActive = true;
                await _tenantService.CreateAsync(tenantRequest);
            }
        }
        private static async Task AddRoles()
        {
            var roles = (List<Role>?)(await _roleManager.GetAsync())?.Entity;
            if (!roles.IsNullOrAny())
            {

                foreach (var item in SetUpData.RoleDefinition)
                {
                    var request = new RoleRequest { Name = item.Name, Code = item.Code, IsActive = true, Description = item.Description, ShortLabel = item.ShortLabel, RoleType = item.RoleType };
                    await _roleManager.CreateAsync(request);
                }
            }
        }
        private static async Task AddUsers()
        {
            Console.WriteLine($"Add users entered");

            var users = (List<User>?)(await _UserService.GetAsync(null)).Entity;
            Console.WriteLine($"Get users");

            if (!users.IsNullOrAny())
            {

                foreach (var userData in SetUpData.UserDefinition)
                {
                    if (userData.TenantId == null)
                    {

                        var userRequest = new UserRequest { Email = userData.Email, IsActive = true, Password = "Canarys@123", FirstName = userData.FirstName, IsDeleted = false, Roles = userData.Role, TenantId = userData.TenantId, Intake = null, Mobile = "9999999999" };
                        await _UserService.CreateAsync(userRequest);
                    }
                    else
                    {
                        var result = await _tenantService.GetAsync();
                        var tenantList = (List<Tenant>?)result.Entity;
                        var userRequest = new UserRequest { Email = userData.Email, IsActive = true, Password = "Canarys@123", FirstName = userData.FirstName, IsDeleted = false, Roles = userData.Role, TenantId = tenantList?.FirstOrDefault().TenantId, Mobile = "9999999999" };
                        await _UserService.CreateAsync(userRequest);
                    }

                }
            }
        }
    }
}
