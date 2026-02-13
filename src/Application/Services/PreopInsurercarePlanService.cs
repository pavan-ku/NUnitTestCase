using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.PreOpActivityInsurerCarePlan;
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
    public class PreopInsurercarePlanService : IPreOpActivityInsurerCarePlan
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private BaseSpecification<PreOpActivityInsurerCarePlan> specification;
        private Expression<Func<PreOpActivityInsurerCarePlan, bool>> expression;

        private const string AlreadyExistsStr = "PreOpActivityInsurerCarePlan already exists";
        private const string DoesNotExistStr = "PreOpActivityInsurerCarePlan  does not exist";

        private int pageSize = 10;
        private int pageNumber = 0;

        public PreopInsurercarePlanService(IRepositoryFactory repositoryFactory,
            IMapper mapper, IHttpContextAccessor httpContextAccessor)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;

            _httpContextAccessor = httpContextAccessor;

        }

        public async Task<EntityResponseModel?> UpdateAsync(IAuditableRequest model)
        {
            Log.Information("Update PreOpActivityInsurerCarePlan {@model}", model);
            PreOpActivityInsurerCarePlanResponse? response = new();
            expression = v => v.IsDeleted != true;
            PreOpActivityInsurerCarePlan? preop = new();
            specification = new BaseSpecification<PreOpActivityInsurerCarePlan>(expression);

            var message = string.Empty;
            PreOpActivityInsurerCarePlanRequest request = (PreOpActivityInsurerCarePlanRequest)model;

            var existingDetails = _repositoryFactory.GetRepository<PreOpActivityInsurerCarePlan>().Find(specification).Where(x => x.Id == request.id).ToList();

            if (existingDetails.IsNullOrAny())
            {
                preop = existingDetails?.FirstOrDefault();
                _mapper.Map(request, preop);
                if (await _repositoryFactory.GetRepository<PreOpActivityInsurerCarePlan>().UpdateAsync(preop))
                {
                    response = _mapper.Map<PreOpActivityInsurerCarePlan, PreOpActivityInsurerCarePlanResponse>(preop);
                    Log.Information(" Updated PreOpActivityInsurerCarePlan response {@Response}", response);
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
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(response, message),
                Entity = preop,
                EntityResponse = response
            };
        }

        public async Task<EntityResponseModel?> CreateAsync(IAuditableRequest model)
        {
            Log.Information("Create New PreOpActivityInsurerCarePlan {@model}", model);
            PreOpActivityInsurerCarePlanResponse? response = new();
            expression = v => v.IsDeleted != true;
            PreOpActivityInsurerCarePlan? preop = new();
            specification = new BaseSpecification<PreOpActivityInsurerCarePlan>(expression);
            var message = string.Empty;
            var request = (PreOpActivityInsurerCarePlanRequest)model;
            var existingDetails = await _repositoryFactory.GetRepository<PreOpActivityInsurerCarePlan>().Find(specification).Where(x => x.Id == request.id).CountAsync();
            if (existingDetails == 0)
            {
                preop = _mapper.Map<PreOpActivityInsurerCarePlanRequest, PreOpActivityInsurerCarePlan>(request);
                await _repositoryFactory.GetRepository<PreOpActivityInsurerCarePlan>().AddAsync(preop);

                response = _mapper.Map<PreOpActivityInsurerCarePlan, PreOpActivityInsurerCarePlanResponse>(preop);
                Log.Information("PreOpActivityInsurerCarePlan Created of {@Response}", response);
            }
            else
            {
                message = AlreadyExistsStr;
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(response, message),
                Entity = preop,
                EntityResponse = response
            };
            return entityResponseModel;
        }

        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            List<PreOpActivityInsurerCarePlanResponse> responses = new();
            expression = v => v.IsDeleted != true;
            List<PreOpActivityInsurerCarePlan> preOp = new();

            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new PreOpActivityInsurerCarePlan(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<PreOpActivityInsurerCarePlan>().CountAsync(expression);
            Log.Information("PreOp Activity InsurerCare Plan Count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                preOp = _repositoryFactory.GetRepository<PreOpActivityInsurerCarePlan>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();

                if (preOp != null)
                {
                    responses = _mapper.Map<List<PreOpActivityInsurerCarePlan>, List<PreOpActivityInsurerCarePlanResponse>>(preOp);
                    Log.Information("List of PreOp Activity InsurerCare Plan Response {@Response}", responses);
                }

            }
            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(responses, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = preOp,
                EntityResponse = responses
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            Log.Information("Delete PreOpActivity InsurerCarePlan with id {@id}", id);

            PreOpActivityInsurerCarePlanResponse? response = new();
            expression = v => v.IsDeleted != true;
            PreOpActivityInsurerCarePlan? preOp = new();
            specification = new BaseSpecification<PreOpActivityInsurerCarePlan>(expression);
            var message = string.Empty;
            var existingDetails = _repositoryFactory.GetRepository<PreOpActivityInsurerCarePlan>().Find(specification).Where(x => x.Id == id).ToList();

            if (existingDetails.IsNullOrAny())
            {
                preOp = existingDetails?.FirstOrDefault();
                preOp.IsDeleted = true;
                await _repositoryFactory.GetRepository<PreOpActivityInsurerCarePlan>().UpdateAsync(preOp);

                response = _mapper.Map<PreOpActivityInsurerCarePlan, PreOpActivityInsurerCarePlanResponse>(preOp);
                Log.Information("Deleted PreOp Activity Insurer Care Plan Response {@Response}", response);

            }
            else
            {
                message = AlreadyExistsStr;
            }


            return true;
        }
        #region Private Methods
        private ISpecification<PreOpActivityInsurerCarePlan> GetSpecification(Expression<Func<PreOpActivityInsurerCarePlan, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<PreOpActivityInsurerCarePlan>(expression);
            //specification.IncludeExp = p => p.Include(o => o.Address);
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
        #endregion
    }
}
