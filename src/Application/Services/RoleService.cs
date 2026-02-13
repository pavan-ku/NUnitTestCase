using AutoMapper;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.Role;
using Naava.Application.Helpers;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.Core.Entities;
using Naava.Infrastructure.Repository.Interfaces;
using Naava.Infrastructure.Specifications;
using Naava.Infrastructure.Specifications.Interfaces;
using Serilog;
using System.Data;
using System.Linq.Expressions;

namespace Naava.Application.Services
{
    public class RoleService : IRoleService
    {
        #region Private Readonly
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private BaseSpecification<Role> specification;
        private Expression<Func<Role, bool>> expression;

        #endregion
        #region Consts
        private const string AlreadyExistsStr = "Role already exists";
        private const string DoesNotExistStr = "Role does not exist";
        #endregion

        #region Private Variables
        private int pageSize = 10;
        private int pageNumber = 0;
        #endregion

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="unitOfWork"></param>
        /// <param name="mapper"></param>
        public RoleService(IRepositoryFactory repositoryFactory,
            IMapper mapper)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
            expression = v => v.IsDeleted != true;
            specification = new BaseSpecification<Role>(expression);
        }

        #region Public Methods
        public async Task<EntityResponseModel> GetAsync(FilterCondition? filterCondition = null)
        {
            List<RoleResponse> roleResponses = new();
            List<Role> roles = new();
            expression = v => v.IsDeleted != true;

            var sortField = "none";
            var sortOrder = 1;
            expression = v => v.IsDeleted != true;

            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;
                expression = expression.GetExpressionFromProperties(new Role(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<Role>().CountAsync(expression);
            Log.Information($" Role Count {count}");
            var _pages = Math.Round(count / (double)pageSize == 0 ? 1 : count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                roles = _repositoryFactory.GetRepository<Role>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();
                if (roles != null)
                {
                    roleResponses = _mapper.Map<List<Role>, List<RoleResponse>>(roles);
                    Log.Information("List of Roles Responses {@Responses}", roleResponses);
                }
            }

            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(roleResponses, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = roles,
                EntityResponse = roleResponses
            };
        }

        public async Task<EntityResponseModel?> CreateAsync(IAuditableRequest model)
        {
            RoleResponse? roleResponse = new();
            Role? role = new();
            expression = v => v.IsDeleted != true;
            Log.Information("Create New Role{@model}", model);
            var message = string.Empty;
            RoleRequest roleRequest = (RoleRequest)model;
            expression = v => v.IsDeleted != true;
            specification = new BaseSpecification<Role>(expression);
            // var existingRole = (List<Role>?)(await GetAsync(FilterConditionHelper.GetInstance().GetFilterCondition(roleCodeStr, RoleRequest.id.ToString()))).Entity;
            var existingRole = _repositoryFactory.GetRepository<Role>().Find(specification).Where(x => x.Id == roleRequest.Id).ToList();
            if (!existingRole.IsNullOrAny())
            {
                role = _mapper.Map<RoleRequest, Role>(roleRequest);
                role.Id = new Guid(Guid.NewGuid().ToString());
                await _repositoryFactory.GetRepository<Role>().AddAsync(role);

                roleResponse = _mapper.Map<Role, RoleResponse>(role);
                Log.Information("RoleResponse created of {@RoleResponse}", roleResponse);

            }
            else
            {
                message = AlreadyExistsStr;
            }
            Console.WriteLine("Completed role addition");
            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(roleResponse, message),
                Entity = role,
                EntityResponse = roleResponse
            };
            return entityResponseModel;
        }
        public async Task<EntityResponseModel?> UpdateAsync(IAuditableRequest model)
        {
            Log.Information("Update Role {@model}", model);
            RoleResponse roleResponse = new();
            Role role = new();

            expression = v => v.IsDeleted != true;
            var message = string.Empty;


            RoleRequest roleRequest = (RoleRequest)model;
            specification = new BaseSpecification<Role>(expression);

            var existingRole = _repositoryFactory.GetRepository<Role>().Find(specification).Where(x => x.Id == roleRequest.Id);
            if (existingRole.IsNullOrAny())
            {
                role = existingRole.FirstOrDefault();

                _mapper.Map(roleRequest, role);
                if (await _repositoryFactory.GetRepository<Role>().UpdateAsync(role))
                {
                    roleResponse = _mapper.Map<Role, RoleResponse>(role);
                    Log.Information("Updated Role response {@RoleResponse}", roleResponse);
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
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(roleResponse, message),
                Entity = role,
                EntityResponse = roleResponse
            };
        }
        public async Task<bool> DeleteAsync(Guid id)
        {
            Log.Information("Delete Role with id {@id}", id);
            RoleResponse roleResponse = new();
            Role role = new();
            var message = string.Empty;
            specification = new BaseSpecification<Role>(expression);
            var existingRole = _repositoryFactory.GetRepository<Role>().Find(specification).Where(x => x.Id == id).ToList();

            if (existingRole.IsNullOrAny())
            {
                role = existingRole.FirstOrDefault();
                role.IsDeleted = true;
                await _repositoryFactory.GetRepository<Role>().UpdateAsync(role);

                roleResponse = _mapper.Map<Role, RoleResponse>(role);
                Log.Information("Deleted Role response {@Role}", roleResponse);

            }
            else
            {
                message = DoesNotExistStr;
            }
            return true;
        }

        #endregion

        #region Private Methods
        private ISpecification<Role> GetSpecification(Expression<Func<Role, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<Role>(expression);
            //specification.IncludeExp = p => p.Include(o => o.UserRoles).ThenInclude(r => r.Role);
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

        public Task<bool> DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }
        #endregion
    }
}
