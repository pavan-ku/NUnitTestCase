using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.UserTenant;
using Naava.Application.Helpers;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.Core.Entities;
using Naava.Infrastructure.Repository.Interfaces;
using Naava.Infrastructure.Specifications;
using Naava.Infrastructure.Specifications.Interfaces;
using Serilog;
using System.Linq.Expressions;

namespace Naava.Application.Services
{
    public class UserTenantService : IUserTenantService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private BaseSpecification<UserTenant> specification;
        private Expression<Func<UserTenant, bool>> expression;

        private const string AlreadyExistsStr = "UserTenant  already exists";
        private const string DoesNotExistStr = "UserTenant  does not exist";

        private int pageSize = 10;
        private int pageNumber = 0;

        public UserTenantService(IRepositoryFactory repositoryFactory,
            IMapper mapper)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
            expression = v => v.IsDeleted != true;
            specification = new BaseSpecification<UserTenant>(expression);
        }

        private ISpecification<UserTenant> GetSpecification(Expression<Func<UserTenant, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<UserTenant>(expression);
            specification.IncludeExp = p => p.Include(a => a.User)
                                             .ThenInclude(u => u.UserRoles.Where(u => u.IsDeleted != true))
                                             .ThenInclude(s => s.Role);

            if (sortField != "none" && !string.IsNullOrEmpty(sortField))
                specification.OrderByDescending = p => p.GetSortOrder(sortField, sortOrder);
            else
                specification.OrderByDescending = p => p.OrderByDescending(p => p.IsDeleted)
                                                   .ThenByDescending(p => p.CreatedDate)
                                                   .ThenByDescending(p => p.Id);
            specification.IsPagingEnabled = true;
            specification.Skip = (pageNumber) * pageSize;
            specification.Take = pageSize;

            return specification;
        }

        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            List<UserTenantResponse> Response = new();
            List<UserTenant> userTenants = new();

            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new UserTenant(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<UserTenant>().CountAsync(expression);
            Log.Information("UserTenant count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                userTenants = _repositoryFactory.GetRepository<UserTenant>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();
                Log.Information("List of services from UserTenant {@services}", userTenants.FirstOrDefault());

                if (userTenants.IsNullOrAny())
                {
                    Response = _mapper.Map<List<UserTenant>, List<UserTenantResponse>>(userTenants);
                    Log.Information("List of Response from UserTenant {@Response}", Response.FirstOrDefault());

                }
            }

            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = userTenants,
                EntityResponse = Response
            };
        }
        public async Task<EntityResponseModel?> CreateAsync(IAuditableRequest model)
        {
            Log.Information("Create new UserTenant {@model}", model);
            UserTenantResponse? Response = new();
            UserTenant? userTenant = new();
            var message = string.Empty;
            var Request = (UserTenantRequest)model;
            var existingDetails = await _repositoryFactory.GetRepository<UserTenant>().Find(specification).Where(x => x.Id == Request.id).CountAsync();
            if (existingDetails == 0)
            {
                Request.isActive = true;
                userTenant = _mapper.Map<UserTenantRequest, UserTenant>(Request);
                await _repositoryFactory.GetRepository<UserTenant>().AddAsync(userTenant);

                Response = _mapper.Map<UserTenant, UserTenantResponse>(userTenant);
                Log.Information("UserTenant created of {@Response}", Response);
            }
            else
            {
                message = AlreadyExistsStr;
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, message),
                Entity = userTenant,
                EntityResponse = Response
            };
            return entityResponseModel;
        }
        #region NotImplemented
        public async Task<bool> DeleteAsync(int id)
        {
            UserTenantResponse? userTenantResponse = new();
            UserTenant? userTenant = new();
            var message = string.Empty;
            var existingRole = _repositoryFactory.GetRepository<UserTenant>().Find(specification).Where(x => x.Id == id).ToList();

            if (existingRole.IsNullOrAny())
            {
                userTenant = existingRole.FirstOrDefault();

                userTenant.IsDeleted = true;
                await _repositoryFactory.GetRepository<UserTenant>().UpdateAsync(userTenant);
                userTenantResponse = _mapper.Map<UserTenant, UserTenantResponse>(userTenant);

            }
            else
            {
                message = DoesNotExistStr;
            }
            return true;
        }
        #endregion

        public async Task<EntityResponseModel?> UpdateAsync(IAuditableRequest model)
        {
            Log.Information("Update UserTenant {@model}", model);
            UserTenantResponse? Response = new();
            UserTenant? userTenant = new();
            var message = string.Empty;
            UserTenantRequest Request = (UserTenantRequest)model;

            var existingDetails = _repositoryFactory.GetRepository<UserTenant>().Find(specification).Where(x => x.Id == Request.id).ToList();

            if (existingDetails.IsNullOrAny())
            {
                userTenant = existingDetails?.FirstOrDefault();
                _mapper.Map(Request, userTenant);
                if (await _repositoryFactory.GetRepository<UserTenant>().UpdateAsync(userTenant))
                {
                    Response = _mapper.Map<UserTenant, UserTenantResponse>(userTenant);
                    Log.Information("Updated UserTenant Response {@Response}", Response);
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
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, message),
                Entity = userTenant,
                EntityResponse = Response
            };
        }
    }
}
