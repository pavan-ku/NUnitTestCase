using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.UserClaim;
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
    public class UserClaimService : IUserClaimService
    {
        #region Private Readonly
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private BaseSpecification<UserClaim> specification;
        private Expression<Func<UserClaim, bool>> expression;

        #endregion
        #region Consts
        private const string AlreadyExistsStr = "UserClaimMapping already exists";
        private const string DoesNotExistStr = "UserClaimMapping does not exist";
        private const string idStr = "UserId";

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
        public UserClaimService(IRepositoryFactory repositoryFactory,
            IMapper mapper)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
        }

        #region Public Methods
        public async Task<EntityResponseModel> GetAsync(FilterCondition? filterCondition = null)
        {
            List<UserClaimResponse> UserClaimResponses = new();
            List<UserClaim> UserClaims = new();
            expression = v => v.IsDeleted != true;

            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;
                expression = expression.GetExpressionFromProperties(new UserClaim(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<UserClaim>().CountAsync(expression);
            Log.Information($"Count of UserClaim {count}");
            var _pages = Math.Round(count / (double)pageSize == 0 ? 1 : (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                UserClaims = _repositoryFactory.GetRepository<UserClaim>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();

                if (UserClaims != null)
                {
                    UserClaimResponses = _mapper.Map<List<UserClaim>, List<UserClaimResponse>>(UserClaims);
                    Log.Information("List of UserClaim Responses {@Response}", UserClaimResponses);

                }
            }

            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(UserClaimResponses, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = UserClaims,
                EntityResponse = UserClaimResponses
            };
        }

        public async Task<EntityResponseModel> CreateAsync(IAuditableRequest model)
        {
            Log.Information("Create New UserClaim{@model}", model);
            UserClaimResponse? UserClaimResponses = new();
            UserClaim? UserClaim = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            UserClaimRequest UserClaimRequest = (UserClaimRequest)model;
            specification = new BaseSpecification<UserClaim>(expression);
            var existingUserClaimMapping = await _repositoryFactory.GetRepository<UserClaim>().Find(specification).Where(x => x.ClaimType == UserClaimRequest.ClaimType).CountAsync();

            if (existingUserClaimMapping == 0)
            {
                UserClaim = _mapper.Map<UserClaimRequest, UserClaim>(UserClaimRequest);
                await _repositoryFactory.GetRepository<UserClaim>().AddAsync(UserClaim);
                UserClaimResponses = _mapper.Map<UserClaim, UserClaimResponse>(UserClaim);
                Log.Information("UserClaim created of {@Response}", UserClaimResponses);
            }
            else
            {
                message = AlreadyExistsStr;
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(UserClaimResponses, message),
                Entity = UserClaim,
                EntityResponse = UserClaimResponses
            };
            return entityResponseModel;
        }
        public async Task<EntityResponseModel> UpdateAsync(IAuditableRequest model)
        {
            Log.Information("Update UserClaim{@model}", model);
            UserClaimResponse UserClaimResponse = new();
            UserClaim? UserClaim = new();
            var message = string.Empty;
            expression = v => v.IsDeleted != true;
            UserClaimRequest UserClaimRequest = (UserClaimRequest)model;
            specification = new BaseSpecification<UserClaim>(expression);
            var existingUserClaim = (List<UserClaim>?)(await GetAsync(FilterConditionHelper.GetInstance().GetFilterCondition(idStr, UserClaimRequest.UserId.ToString()))).Entity;
            // var existingUserClaim = _repositoryFactory.GetRepository<UserClaim>().Find(specification).Where(x => x.UserId == UserClaimRequest.UserId).ToList();

            if (existingUserClaim.IsNullOrAny())
            {
                UserClaim = existingUserClaim.FirstOrDefault();

                UserClaim.ClaimType = UserClaimRequest.ClaimType;
                UserClaim.ClaimValue = UserClaimRequest.ClaimValue;
                if (await _repositoryFactory.GetRepository<UserClaim>().UpdateAsync(UserClaim))
                {
                    UserClaimResponse = _mapper.Map<UserClaim, UserClaimResponse>(UserClaim);
                    Log.Information("Updated UserClaim Response {@responses}", UserClaimResponse);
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
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(UserClaimResponse, message),
                Entity = UserClaim,
                EntityResponse = UserClaimResponse
            };


        }
        public async Task<bool> DeleteAsync(Guid UserId)
        {
            Log.Information("Delete UserClaim with id {@id}", UserId);
            UserClaimResponse? UserClaimResponse = new();
            UserClaim? UserClaim = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            specification = new BaseSpecification<UserClaim>(expression);
            var existingUserRoleMapping = _repositoryFactory.GetRepository<UserClaim>().Find(specification).Where(x => x.UserId == UserId).ToList();

            if (existingUserRoleMapping.IsNullOrAny())
            {
                UserClaim = existingUserRoleMapping.FirstOrDefault();
                UserClaim.IsDeleted = true;
                await _repositoryFactory.GetRepository<UserClaim>().UpdateAsync(UserClaim);
                UserClaimResponse = _mapper.Map<UserClaim, UserClaimResponse>(UserClaim);
                Log.Information("Deleted UserClaim Response {@Responses}", UserClaimResponse);
            }
            else
            {
                message = DoesNotExistStr;
            }
            return true;
        }
        #endregion

        #region Private Methods
        private ISpecification<UserClaim> GetSpecification(Expression<Func<UserClaim, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<UserClaim>(expression);
            //specification.IncludeExp = p => p.Include(o => o.EmployeeRoles);
            if (sortField != "none" && !string.IsNullOrEmpty(sortField))
                specification.OrderByDescending = p => p.GetSortOrder(sortField, sortOrder);
            else
                specification.OrderByDescending = p => p.OrderByDescending(p => p.IsDeleted)
                                                   .ThenByDescending(p => p.CreatedDate)
                                                   .ThenByDescending(p => p.Id);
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
