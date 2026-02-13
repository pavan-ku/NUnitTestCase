using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.UserToken;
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
    public class UserTokenService : IUserTokenService
    {
        #region Private Readonly
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private BaseSpecification<UserToken> specification;
        private Expression<Func<UserToken, bool>> expression;
        #endregion
        #region Consts
        private const string AlreadyExistsStr = "UserToken already exists";
        private const string DoesNotExistStr = "UserToken does not exist";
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
        public UserTokenService(IRepositoryFactory repositoryFactory,
            IMapper mapper,
            IHttpContextAccessor httpContextAccessor)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
            expression = v => v.IsDeleted != true;
            specification = new BaseSpecification<UserToken>(expression);
        }

        #region Public Methods
        public async Task<EntityResponseModel> GetAsync(FilterCondition? filterCondition = null)
        {
            List<UserTokenResponse> UserTokenResponses = new();
            List<UserToken> UserTokens = new();

            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;
                expression = expression.GetExpressionFromProperties(new UserToken(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<UserToken>().CountAsync(expression);
            Log.Information("UserToken count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize == 0 ? 1 : (count / (double)pageSize), MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                UserTokens = _repositoryFactory.GetRepository<UserToken>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();

                if (UserTokens != null)
                {
                    UserTokenResponses = _mapper.Map<List<UserToken>, List<UserTokenResponse>>(UserTokens);
                    Log.Information("List of UserToken response{@UserTokenResponses}", UserTokenResponses);
                }
            }

            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(UserTokenResponses, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = UserTokens,
                EntityResponse = UserTokenResponses
            };
        }

        public async Task<EntityResponseModel> CreateAsync(IAuditableRequest model)
        {
            Log.Information("Create New UserToken{@model}", model);
            UserTokenResponse? UserTokenResponse = new();
            UserToken? UserToken = new();
            var message = string.Empty;
            UserTokenRequest UserTokenRequest = (UserTokenRequest)model;

            var existingUsertoken = await _repositoryFactory.GetRepository<UserToken>().Find(specification).Where(x => x.Id == UserTokenRequest.UserId).CountAsync();

            if (existingUsertoken == 0)
            {
                UserToken = _mapper.Map<UserTokenRequest, UserToken>(UserTokenRequest);

                await _repositoryFactory.GetRepository<UserToken>().AddAsync(UserToken);

                UserTokenResponse = _mapper.Map<UserToken, UserTokenResponse>(UserToken);
                Log.Information(" UserToken Created of {@UserTokenResponse}", UserTokenResponse);

            }
            else
            {
                message = AlreadyExistsStr;
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(UserTokenResponse, message),
                Entity = UserToken,
                EntityResponse = UserTokenResponse
            };
            return entityResponseModel;
        }
        public async Task<EntityResponseModel> UpdateAsync(IAuditableRequest model)
        {
            UserTokenResponse? UserTokenResponse = new();
            UserToken? UserToken = new();
            Log.Information("Update current UserToken{@model}", model);
            var message = string.Empty;
            UserTokenRequest UserTokenRequest = (UserTokenRequest)model;

            var existingUsertoken = _repositoryFactory.GetRepository<UserToken>().Find(specification).Where(x => x.Id == UserTokenResponse.UserId).ToList();

            if (existingUsertoken.IsNullOrAny())
            {
                UserToken = existingUsertoken.FirstOrDefault();

                UserToken = _mapper.Map<UserTokenRequest, UserToken>(UserTokenRequest);

                if (await _repositoryFactory.GetRepository<UserToken>().UpdateAsync(UserToken))
                {

                    UserTokenResponse = _mapper.Map<UserToken, UserTokenResponse>(UserToken);
                    Log.Information("Updated UserToken Responses{@UserTokenResponse}", UserTokenResponse);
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
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(UserTokenResponse, message),
                Entity = UserToken,
                EntityResponse = UserTokenResponse
            };
        }
        public async Task<bool> DeleteAsync(Guid Userid)
        {
            Log.Information("Delete UserToken with id {@Userid}", Userid);
            UserTokenResponse UserTokenResponse = new();
            UserToken UserToken = new();
            var message = string.Empty;
            var existingUsertoken = _repositoryFactory.GetRepository<UserToken>().Find(specification).Where(x => x.UserId == Userid).ToList();

            if (existingUsertoken.IsNullOrAny())
            {
                UserToken = existingUsertoken.FirstOrDefault();
                UserToken.IsDeleted = true;
                await _repositoryFactory.GetRepository<UserToken>().UpdateAsync(UserToken);

                UserTokenResponse = _mapper.Map<UserToken, UserTokenResponse>(UserToken);
                Log.Information(" Deleted  UserToken Responses {@UserTokenResponse}", UserTokenResponse);
            }
            else
            {
                message = DoesNotExistStr;
            }
            return true;
        }
        #endregion

        #region Private Methods
        private ISpecification<UserToken> GetSpecification(Expression<Func<UserToken, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<UserToken>(expression);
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
        private FilterCondition GetFilterCondition(string propertyName, string value)
        {
            FilterModel[] filterModels = new FilterModel[1]
          {
                new FilterModel
                {
                    Key = propertyName,
                    Value = value,
                    Combination = FilterCombination.And,
                    Type = FilterType.e.ToString()
                }
          };
            FilterCondition filterCondition = new()
            {
                FilterModels = new List<FilterModel[]> { filterModels },
                PageNumber = 1,
                PageSize = 10,
                Combination = new FilterCombination[] { FilterCombination.And },
            };
            return filterCondition;
        }

        public Task<bool> DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }
        #endregion
    }
}
