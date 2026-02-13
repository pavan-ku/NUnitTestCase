using AutoMapper;
using Microsoft.AspNetCore.Http;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.UserLogin;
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
    public class UserLoginService : IUserLoginService
    {
        #region Private Readonly
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private Expression<Func<UserLogin, bool>> expression;
        private BaseSpecification<UserLogin> specification;

        #endregion
        #region Consts
        private const string AlreadyExistsStr = "UserLogin already exists";
        private const string DoesNotExistStr = "UserLogin does not exist";
        private const string userloginStr = "userlogin";
        private const string idStr = "userid";

        #endregion

        #region Private Variables
        private int pageSize = 10;
        private int pageNumber = 1;
        #endregion

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="unitOfWork"></param>
        /// <param name="mapper"></param>
        public UserLoginService(IRepositoryFactory repositoryFactory,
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
            List<UserLoginResponse> UserLoginResponses = new();
            expression = v => v.IsDeleted != true;
            List<UserLogin> UserLogins = new();

            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;
                expression = expression.GetExpressionFromProperties(new UserLogin(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<UserLogin>().CountAsync(expression);
            Log.Information("UserLogin count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize == 0 ? 1 : count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                UserLogins = _repositoryFactory.GetRepository<UserLogin>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();

                if (UserLogins != null)
                {
                    UserLoginResponses = _mapper.Map<List<UserLogin>, List<UserLoginResponse>>(UserLogins);
                    Log.Information("List of UserLogin Responses {@Response}", UserLoginResponses.FirstOrDefault());
                }
            }

            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(UserLoginResponses, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = UserLogins,
                EntityResponse = UserLoginResponses
            };
        }

        public async Task<EntityResponseModel> CreateAsync(IAuditableRequest model)
        {
            Log.Information("Create New UserLogin{@model}", model);

            UserLoginResponse? UserLoginResponses = null;
            expression = v => v.IsDeleted != true;
            UserLogin? UserLogin = null;
            specification = new BaseSpecification<UserLogin>(expression);
            var message = string.Empty;
            UserLoginRequest UserLoginRequest = (UserLoginRequest)model;
            var existinguserlogin = (List<UserLogin>?)(await GetAsync(FilterConditionHelper.GetInstance().GetFilterCondition(userloginStr, UserLoginRequest.ProviderDisplayName))).Entity;
            if (!existinguserlogin.IsNullOrAny())
            {
                UserLogin = _mapper.Map<UserLoginRequest, UserLogin>(UserLoginRequest);
                await _repositoryFactory.GetRepository<UserLogin>().AddAsync(UserLogin);
                UserLoginResponses = _mapper.Map<UserLogin, UserLoginResponse>(UserLogin);
                Log.Information("UserLogin Created of {@Response}", UserLoginResponses);

            }
            else
            {
                message = AlreadyExistsStr;
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(UserLoginResponses, message),
                Entity = UserLogin,
                EntityResponse = UserLoginResponses
            };
            return entityResponseModel;
        }
        public async Task<EntityResponseModel> UpdateAsync(IAuditableRequest model)
        {
            Log.Information("Update UserLogin{@model}", model);
            UserLoginResponse UserLoginResponses = null;
            expression = v => v.IsDeleted != true;
            UserLogin UserLogin = null;
            specification = new BaseSpecification<UserLogin>(expression);
            var message = string.Empty;
            UserLoginRequest UserLoginRequest = (UserLoginRequest)model;

            var existinguserlogin = (List<UserLogin>)(await GetAsync(FilterConditionHelper.GetInstance().GetFilterCondition(userloginStr, UserLoginRequest.ProviderDisplayName))).Entity;

            if (existinguserlogin.IsNullOrAny())
            {
                UserLogin = existinguserlogin.FirstOrDefault();

                UserLogin = _mapper.Map<UserLoginRequest, UserLogin>(UserLoginRequest);
                if (await _repositoryFactory.GetRepository<UserLogin>().UpdateAsync(UserLogin))
                {
                    UserLoginResponses = _mapper.Map<UserLogin, UserLoginResponse>(UserLogin);
                    Log.Information("Updated UserLogin responses {@UserLoginResponses}", UserLoginResponses);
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
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(UserLoginResponses, message),
                Entity = UserLogin,
                EntityResponse = UserLoginResponses
            };
        }
        public async Task<bool> DeleteAsync(Guid id)
        {
            Log.Information("Delete UserLogin with id {@id}", id);
            UserLoginResponse UserLoginResponse = null;
            expression = v => v.IsDeleted != true;
            UserLogin UserLogin = new();
            specification = new BaseSpecification<UserLogin>(expression);
            var message = string.Empty;
            var existingRole = (List<UserLogin>)(await GetAsync(FilterConditionHelper.GetInstance().GetFilterCondition(idStr, id.ToString()))).Entity;

            if (existingRole.IsNullOrAny())
            {
                UserLogin = existingRole.FirstOrDefault();
                UserLogin.IsDeleted = true;
                await _repositoryFactory.GetRepository<UserLogin>().UpdateAsync(UserLogin);
                UserLoginResponse = _mapper.Map<UserLogin, UserLoginResponse>(UserLogin);
                Log.Information("Deleted  UserLogin Response {@UserLoginResponses}", UserLoginResponse);
            }
            else
            {
                message = DoesNotExistStr;
            }
            return true;
        }

        #endregion

        #region Private Methods
        private ISpecification<UserLogin> GetSpecification(Expression<Func<UserLogin, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<UserLogin>(expression);
            //specification.IncludeExp = p => p.Include(o => o.EmployeeRoles);
            if (sortField != "none" && !string.IsNullOrEmpty(sortField))
                specification.OrderByDescending = p => p.GetSortOrder(sortField, sortOrder);
            else
                specification.OrderByDescending = p => p.OrderByDescending(p => p.IsDeleted)
                                                   .ThenByDescending(p => p.CreatedDate);
            //.ThenByDescending(p => p.Id);
            specification.IsPagingEnabled = true;
            specification.Skip = (pageNumber - 1) * pageSize;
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
