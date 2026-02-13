using AutoMapper;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.RoleClaim;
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
    public class RoleClaimService : IRoleClaimService
    {
        #region Private Readonly
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private BaseSpecification<RoleClaim> specification;
        private Expression<Func<RoleClaim, bool>> expression;
        #endregion
        #region Consts
        private const string AlreadyExistsStr = "Role Claim already exists";
        private const string DoesNotExistStr = "Role Claim does not exist";
        private const string ridStr = "RoleId";
        private const string idStr = "Id";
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
        /// 

        public RoleClaimService(IRepositoryFactory repositoryFactory,
             IMapper mapper)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
        }

        #region Public Methods

        public async Task<EntityResponseModel> GetAsync(FilterCondition? filterCondition = null)
        {
            List<RoleClaimResponse> RoleClaimResponses = new();
            List<RoleClaim> RoleClaims = new();
            expression = v => v.IsDeleted != true;
            var sortField = "none";
            var sortOrder = 1;

            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;
                expression = expression.GetExpressionFromProperties(new RoleClaim(), filterCondition);
            }

            int count = await _repositoryFactory.GetRepository<RoleClaim>().CountAsync(expression);
            Log.Information(" Application Role Claim Count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize == 0 ? 1 : count / (double)pageSize, MidpointRounding.ToPositiveInfinity);

            if (count != 0)
            {
                RoleClaims = _repositoryFactory.GetRepository<RoleClaim>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();

                if (RoleClaims != null)
                {
                    RoleClaimResponses = _mapper.Map<List<RoleClaim>, List<RoleClaimResponse>>(RoleClaims);
                    Log.Information("List of RoleClaimResponsesresponse {@Responses}", RoleClaimResponses);

                }
            }

            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(RoleClaimResponses, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = RoleClaims,
                EntityResponse = RoleClaimResponses
            };
        }

        public async Task<EntityResponseModel> CreateAsync(IAuditableRequest model)
        {
            Log.Information("Create New RoleClaim{@model}", model);
            RoleClaimResponse RoleClaimResponse = new();
            RoleClaim RoleClaim = new();
            expression = v => v.IsDeleted != true;
            specification = new BaseSpecification<RoleClaim>(expression);
            var message = string.Empty;
            RoleClaimRequest RoleClaimRequest = (RoleClaimRequest)model;
            var existingRoleClaim = (List<RoleClaim>?)(await GetAsync(GetFilterCondition(ridStr, RoleClaimRequest.RoleId.ToString()))).Entity;
            // var existingRoleClaim = _repositoryFactory.GetRepository<RoleClaim>().Find(specification).Where(x => x.RoleId == RoleClaimRequest.RoleId).ToList();
            if (!existingRoleClaim.IsNullOrAny())
            {
                RoleClaim = _mapper.Map<RoleClaimRequest, RoleClaim>(RoleClaimRequest);
                await _repositoryFactory.GetRepository<RoleClaim>().AddAsync(RoleClaim);
                RoleClaimResponse = _mapper.Map<RoleClaim, RoleClaimResponse>(RoleClaim);

                Log.Information(" RoleClaims Created of  {@Response}", RoleClaimResponse);
            }
            else
            {
                message = AlreadyExistsStr;
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(RoleClaimResponse, message),
                Entity = RoleClaim,
                EntityResponse = RoleClaimResponse
            };
            return entityResponseModel;
        }

        public async Task<EntityResponseModel> UpdateAsync(IAuditableRequest model)
        {
            Log.Information("Update current RoleClaim{@model}", model);
            RoleClaimResponse RoleClaimResponse = new();
            RoleClaim? RoleClaim = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            RoleClaimRequest RoleClaimRequest = (RoleClaimRequest)model;
            specification = new BaseSpecification<RoleClaim>(expression);
            var existingRoleClaim = (List<RoleClaim>?)(await GetAsync(GetFilterCondition(ridStr, RoleClaimRequest.RoleId.ToString()))).Entity;
            // var existingRoleClaim = _repositoryFactory.GetRepository<RoleClaim>().Find(specification).Where(x => x. == RoleClaimRequest.RoleId).ToList();
            if (existingRoleClaim.IsNullOrAny())
            {
                RoleClaim = existingRoleClaim.FirstOrDefault();

                RoleClaim = _mapper.Map<RoleClaimRequest, RoleClaim>(RoleClaimRequest);
                if (await _repositoryFactory.GetRepository<RoleClaim>().UpdateAsync(RoleClaim))
                {
                    RoleClaimResponse = _mapper.Map<RoleClaim, RoleClaimResponse>(RoleClaim);
                    Log.Information(" Updated RoleClaim Response {@Response}", RoleClaimResponse);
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
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(RoleClaimResponse, message),
                Entity = RoleClaim,
                EntityResponse = RoleClaimResponse
            };
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            Log.Information("Delete application Role Claim with id {@id}", id);
            RoleClaimResponse RoleClaimResponse = null;
            RoleClaim RoleClaim = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            specification = new BaseSpecification<RoleClaim>(expression);
            var existingRoleClaim = (List<RoleClaim>?)(await GetAsync(GetFilterCondition(idStr, id.ToString()))).Entity;

            if (existingRoleClaim.IsNullOrAny())
            {
                RoleClaim = existingRoleClaim.FirstOrDefault();
                RoleClaim.IsDeleted = true;
                await _repositoryFactory.GetRepository<RoleClaim>().UpdateAsync(RoleClaim);
                RoleClaimResponse = _mapper.Map<RoleClaim, RoleClaimResponse>(RoleClaim);
                Log.Information("Deleted Application Role Claim Response  {@id}", RoleClaimResponse);
            }
            else
            {
                message = DoesNotExistStr;
            }
            return true;
        }
        #endregion

        #region Private Methods
        private ISpecification<RoleClaim> GetSpecification(Expression<Func<RoleClaim, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<RoleClaim>(expression);
            if (expression == null)
                expression = v => v.IsDeleted != true;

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
