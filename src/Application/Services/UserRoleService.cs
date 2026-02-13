using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.UserRole;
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
    public class UserRoleService : IUserRoleService
    {
        #region Private Readonly
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private BaseSpecification<UserRole> specification;
        private Expression<Func<UserRole, bool>> expression;

        #endregion
        #region Consts
        private const string AlreadyExistsStr = "userrole already exists";
        private const string DoesNotExistStr = "userrole does not exist";
        private const string uidStr = "UserId";
        private const string userDoesNotFound = "UserRole Not Found";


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
        public UserRoleService(IRepositoryFactory repositoryFactory,
            IMapper mapper,
            IHttpContextAccessor httpContextAccessor)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;

            _httpContextAccessor = httpContextAccessor;

        }

        #region Public Methods
        public async Task<EntityResponseModel> GetAsync(FilterCondition? filterCondition = null)
        {
            List<UserRoleResponse> UserRoleResponses = new();
            expression = v => v.IsDeleted != true;
            List<UserRole> UserRoles = new();

            var message = string.Empty;
            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;
                expression = expression.GetExpressionFromProperties(new UserRole(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<UserRole>().CountAsync(expression);
            Log.Information("UserRoles Count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize == 0 ? 1 : count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                UserRoles = _repositoryFactory.GetRepository<UserRole>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();

                if (UserRoles.IsNullOrAny())
                {
                    UserRoleResponses = _mapper.Map<List<UserRole>, List<UserRoleResponse>>(UserRoles);
                    Log.Information("List of UserRoles Response{@UserRoleResponses}", UserRoleResponses);
                }
                else
                {
                    message = AlreadyExistsStr;
                }
            }

            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(UserRoleResponses, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = UserRoles,
                EntityResponse = UserRoleResponses
            };
        }

        public async Task<EntityResponseModel> CreateAsync(IAuditableRequest model)
        {
            Log.Information("Create New UserRole{@model}", model);

            UserRoleResponse? UserRoleResponses = new();
            expression = v => v.IsDeleted != true;
            UserRole? UserRole = new();
            specification = new BaseSpecification<UserRole>(expression);
            var message = string.Empty;
            UserRoleRequest UserRoleRequest = (UserRoleRequest)model;
            var existingUserrole = await _repositoryFactory.GetRepository<UserRole>().Find(specification).Where(x => (x.UserId == UserRoleRequest.UserId) && (x.RoleId == UserRoleRequest.RoleId)).CountAsync();
            if (existingUserrole == 0)
            {
                UserRole = _mapper.Map<UserRoleRequest, UserRole>(UserRoleRequest);
                await _repositoryFactory.GetRepository<UserRole>().AddAsync(UserRole);
                UserRoleResponses = _mapper.Map<UserRole, UserRoleResponse>(UserRole);
                Log.Information(" UserRole Created of {@UserRoleResponses}", UserRoleResponses);
            }
            else
            {
                message = userDoesNotFound;
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(UserRoleResponses, message),
                Entity = UserRole,
                EntityResponse = UserRoleResponses
            };
            return entityResponseModel;
        }
        public async Task<EntityResponseModel> UpdateAsync(IAuditableRequest model)
        {
            Log.Information("Update UserRole {@model}", model);
            UserRoleResponse UserRoleResponse = null;
            expression = v => v.IsDeleted != true;
            UserRole UserRole = null;
            specification = new BaseSpecification<UserRole>(expression);
            var message = string.Empty;
            UserRoleRequest UserRoleRequest = (UserRoleRequest)model;

            var existingUserrole = _repositoryFactory.GetRepository<UserRole>().Find(specification).Where(x => x.UserId == UserRoleRequest.UserId).ToList();
            if (existingUserrole.IsNullOrAny())
            {
                UserRole = existingUserrole.FirstOrDefault();

                UserRole = _mapper.Map<UserRoleRequest, UserRole>(UserRoleRequest);
                if (await _repositoryFactory.GetRepository<UserRole>().UpdateAsync(UserRole))
                {
                    UserRoleResponse = _mapper.Map<UserRole, UserRoleResponse>(UserRole);
                    Log.Information("Updated UserRole response {@Response}", UserRoleResponse);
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
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(UserRoleResponse, message),
                Entity = UserRole,
                EntityResponse = UserRoleResponse
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            Log.Information("Delete UserRole with id {@id}", id);
            UserRoleResponse UserRoleResponse = null;
            expression = v => v.IsDeleted != true;
            UserRole UserRole = new();
            specification = new BaseSpecification<UserRole>(expression);
            var message = string.Empty;
            var existingUserrole = _repositoryFactory.GetRepository<UserRole>().Find(specification).Where(x => x.Id == id).ToList();
            if (existingUserrole.IsNullOrAny())
            {
                UserRole = existingUserrole.FirstOrDefault();
                UserRole.IsDeleted = true;
                await _repositoryFactory.GetRepository<UserRole>().UpdateAsync(UserRole);
                UserRoleResponse = _mapper.Map<UserRole, UserRoleResponse>(UserRole);
                Log.Information("Deleted UserRole Responses {@UserRoleResponse}", UserRoleResponse);
            }
            else
            {
                message = DoesNotExistStr;
            }
            return true;
        }

        #endregion

        #region Private Methods
        private ISpecification<UserRole> GetSpecification(Expression<Func<UserRole, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<UserRole>(expression);
            specification.IncludeExp = p => p.Include(o => o.User).Include(o => o.Role);
            if (sortField != "none" && !string.IsNullOrEmpty(sortField))
                specification.OrderByDescending = p => p.GetSortOrder(sortField, sortOrder);
            else
                specification.OrderByDescending = p => p.OrderByDescending(p => p.IsDeleted)
                                                   .ThenByDescending(p => p.CreatedDate);
            //.ThenByDescending(p => p.Id);
            specification.IsPagingEnabled = true;
            specification.Skip = (pageNumber) * pageSize;
            specification.Take = pageSize;

            return specification;
        }

        //public Task<bool> DeleteAsync(int id)
        //{
        //    throw new NotImplementedException();
        //}
        #endregion
    }

}
