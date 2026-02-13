using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.Tenant;
using Naava.Application.DTO.User;
using Naava.Application.Helpers;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.Core.Entities;
using Naava.Infrastructure.Context;
using Naava.Infrastructure.Helpers;
using Naava.Infrastructure.Repository.Interfaces;
using Naava.Infrastructure.Specifications;
using Naava.Infrastructure.Specifications.Interfaces;
using Serilog;
using System.Linq.Expressions;
using System.Security.Claims;

namespace Naava.Application.Services
{
    public class TenantService : ITenantService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IConfiguration _configuration;
        private readonly Lazy<IUserService> _UserService;
        private BaseSpecification<Tenant> specification;
        private Expression<Func<Tenant, bool>> expression;

        private const string AlreadyExistsStr = "Tenant  already exists";
        private const string DoesNotExistStr = "Tenant does not exist";
        private const string idStr = "TenantId";
        private Tenant tenant;
        private int pageSize = 10;
        private int pageNumber = 0;

        public TenantService(IRepositoryFactory repositoryFactory, IConfiguration configuration,
            IMapper mapper, Lazy<IUserService> UserService,
            IHttpContextAccessor httpContextAccessor)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
            _configuration = configuration;
            _UserService = UserService;
        }
        public async Task<Tenant> GetTenantByUserId()
        {
            var userId = _httpContextAccessor?.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var user1 = await _UserService.Value.GetAsync(FilterConditionHelper.GetInstance().GetFilterCondition("Id", userId));
            var user = ((List<UserResponse>)user1.APIResponse.data).First();
            var tenantData = await GetAsync(FilterConditionHelper.GetInstance().GetFilterCondition(idStr, user.TenantId.ToString()));

            tenant = ((List<Tenant>)tenantData.Entity).First();

            return tenant;
            //var tenantData = _repositoryFactory.GetRepository<Tenant>().Find(specification).Where(x => x.TenantId == user.TenantId).ToList().First();
            //return tenantData;
        }

        public async Task<EntityResponseModel> UpdateAsync(TenantRequest model)
        {
            Log.Information("Update Tenant {@model}", model);
            TenantResponse? tenantResponse = new();
            Tenant? tenant = new();
            var message = string.Empty;
            expression = v => v.IsActive != false;
            TenantRequest tenantRequest = (TenantRequest)model;
            specification = new BaseSpecification<Tenant>(expression);
            var existingDetails = _repositoryFactory.GetRepository<Tenant>().Find(specification).Where(x => x.TenantId == tenantRequest.TenantId).ToList();

            if (existingDetails.IsNullOrAny())
            {
                tenant = existingDetails?.FirstOrDefault();
                _mapper.Map(tenantRequest, tenant);
                if (await _repositoryFactory.GetRepository<Tenant>().UpdateAsync(tenant))
                {
                    tenantResponse = _mapper.Map<Tenant
                        , TenantResponse>(tenant);
                    Log.Information("Updated Tenant Response {@Response}", tenantResponse);
                }
                else
                {
                    //Failed to Update
                    message = "Failed to Update";
                };
            }
            else
            {
                message = DoesNotExistStr;
            }


            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(tenantResponse, message),
                Entity = tenant,
                EntityResponse = tenantResponse
            };
        }

        public async Task<EntityResponseModel> CreateAsync(TenantRequest model)
        {
            Log.Information("Create New Tenant {@model}", model);
            TenantResponse? tenantResponse = new();
            Tenant? tenant = new();
            var message = string.Empty;
            expression = v => v.IsActive != false;
            var tenantRequest = (TenantRequest)model;
            specification = new BaseSpecification<Tenant>(expression);
            var existingDetails = await _repositoryFactory.GetRepository<Tenant>().Find(specification).Where(x => x.TenantId == tenantRequest.TenantId).CountAsync();
            if (existingDetails == 0)
            {
                tenant = _mapper.Map<TenantRequest, Tenant>(tenantRequest);
                await _repositoryFactory.GetRepository<Tenant>().AddAsync(tenant);

                await CreateDbAsync(tenant);
                tenantResponse = _mapper.Map<Tenant, TenantResponse>(tenant);
                Log.Information("Tenant created of {@Response}", tenantResponse);
            }
            else
            {
                message = AlreadyExistsStr;
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(tenantResponse, message),
                Entity = tenant,
                EntityResponse = tenantResponse
            };
            return entityResponseModel;
        }

        public async Task<EntityResponseModel> GetAsync(FilterCondition? filterCondition = null)
        {
            List<TenantResponse> tenantResponses = new();
            List<Tenant> tenants = new();
            expression = v => v.IsDeleted != true;

            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new Tenant(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<Tenant>().CountAsync(expression);
            Log.Information("Tenant count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                tenants = _repositoryFactory.GetRepository<Tenant>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();
                Log.Information("List of QuestionnairePattern tenants {@tenants}", tenants.FirstOrDefault());
                if (tenants != null)
                {
                    tenantResponses = _mapper.Map<List<Tenant>, List<TenantResponse>>(tenants);
                    Log.Information("List of QuestionnairePattern tenantResponses {@tenants}", tenantResponses.FirstOrDefault());

                }
            }

            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(tenantResponses, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = tenants,
                EntityResponse = tenantResponses
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return true;
        }
        #region Private Methods
        public async Task<bool> CreateDbAsync(Tenant tenant)
        {
            var connection = new ShardingConnectionStringHelper(_configuration).SetDatabaseInConnectionString(tenant);

            var dataOptions = new DbContextOptionsBuilder<DataContext>()
        .UseMySQL(connection)
        .Options;

            using (var datacontext = new DataContext(dataOptions))
            {
                await datacontext.Database.MigrateAsync();
                await datacontext.SeedDataAsync();
            }
            return true;
        }
        private ISpecification<Tenant> GetSpecification(Expression<Func<Tenant, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<Tenant>(expression);
            //specification.IncludeExp = p => p.Include(o => o.EmployeeRoles);
            if (sortField != "none" && !string.IsNullOrEmpty(sortField))
                specification.OrderByDescending = p => p.GetSortOrder(sortField, sortOrder);
            else
                specification.OrderByDescending = p => p.OrderByDescending(p => p.IsActive)
                                                   //.ThenByDescending(p => p.CreatedDate)
                                                   .ThenByDescending(p => p.TenantId);
            specification.IsPagingEnabled = true;
            specification.Skip = (pageNumber) * pageSize;
            specification.Take = pageSize;

            return specification;
        }
        #endregion
    }
}
