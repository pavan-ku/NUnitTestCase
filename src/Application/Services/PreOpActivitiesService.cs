using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.PreOpActivity;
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
    public class PreOpActivitiesService : IPreOpActivityService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private BaseSpecification<PreOpActivity> specification;
        private Expression<Func<PreOpActivity, bool>> expression;

        private const string AlreadyExistsStr = "PreOpActivity already exists";
        private const string DoesNotExistStr = "PreOpActivity does not exist";

        private int pageSize = 10;
        private int pageNumber = 1;

        public PreOpActivitiesService(IRepositoryFactory repositoryFactory,
            IMapper mapper, IHttpContextAccessor httpContextAccessor)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;

            _httpContextAccessor = httpContextAccessor;

        }

        public async Task<EntityResponseModel?> UpdateAsync(IAuditableRequest model)
        {
            Log.Information("Update Current PreOpActivity  {@model}", model);
            PreOpActivityResponse? response = new();
            expression = v => v.IsDeleted != true;
            PreOpActivity? preOpActivity = new();
            specification = new BaseSpecification<PreOpActivity>(expression);
            var message = string.Empty;
            PreOpActivityRequest preopActivityRequest = (PreOpActivityRequest)model;

            var existingDetails = _repositoryFactory.GetRepository<PreOpActivity>().Find(specification).Where(x => x.Id == preopActivityRequest.id).ToList();

            if (existingDetails.IsNullOrAny())
            {
                preOpActivity = existingDetails?.FirstOrDefault();

                preOpActivity.ShortName = preopActivityRequest.ShortName;
                preOpActivity.LongName = preopActivityRequest.LongName;
                if (await _repositoryFactory.GetRepository<PreOpActivity>().UpdateAsync(preOpActivity))
                {
                    response = _mapper.Map<PreOpActivity, PreOpActivityResponse>(preOpActivity);
                    Log.Information(" Updated PreOpActivity Response {@Response}", response);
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
                Entity = preOpActivity,
                EntityResponse = response
            };
        }

        public async Task<EntityResponseModel?> CreateAsync(IAuditableRequest model)
        {
            Log.Information("Create New PreOpActivity  {@model}", model);
            PreOpActivityResponse? response = new();
            expression = v => v.IsDeleted != true;
            PreOpActivity? preOpActivity = new();
            specification = new BaseSpecification<PreOpActivity>(expression);
            var message = string.Empty;
            var request = (PreOpActivityRequest)model;
            var existingDetails = await _repositoryFactory.GetRepository<PreOpActivity>().Find(specification).Where(x => x.Id == request.id).CountAsync();
            if (existingDetails == 0)
            {
                preOpActivity = _mapper.Map<PreOpActivityRequest, PreOpActivity>(request);
                await _repositoryFactory.GetRepository<PreOpActivity>().AddAsync(preOpActivity);

                response = _mapper.Map<PreOpActivity, PreOpActivityResponse>(preOpActivity);
                Log.Information("Check the Response which has been Created for a new PreOpActivity {@Response}", response);
            }
            else
            {
                message = AlreadyExistsStr;
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(response, message),
                Entity = preOpActivity,
                EntityResponse = response
            };
            return entityResponseModel;
        }

        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            List<PreOpActivityResponse> response = new();
            expression = v => v.IsDeleted != true;
            List<PreOpActivity> preOpActivities = new();

            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new PreOpActivity(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<PreOpActivity>().CountAsync(expression);
            Log.Information(" PreOpActivity Count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                preOpActivities = _repositoryFactory.GetRepository<PreOpActivity>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();

                if (preOpActivities != null)
                {
                    response = _mapper.Map<List<PreOpActivity>, List<PreOpActivityResponse>>(preOpActivities);
                    Log.Information("List of PreOpActivity Response {@Response}", response);
                }
            }

            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(response, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = preOpActivities,
                EntityResponse = response
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            Log.Information("Delete PreOpActivity with id {@id}", id);
            PreOpActivityResponse? response = new();
            expression = v => v.IsDeleted != true;
            PreOpActivity? preOpActivity = new();
            specification = new BaseSpecification<PreOpActivity>(expression);
            var message = string.Empty;
            var existingDetails = _repositoryFactory.GetRepository<PreOpActivity>().Find(specification).Where(x => x.Id == id).ToList();

            if (existingDetails.IsNullOrAny())
            {
                preOpActivity = existingDetails?.FirstOrDefault();
                preOpActivity.IsDeleted = true;
                await _repositoryFactory.GetRepository<PreOpActivity>().UpdateAsync(preOpActivity);

                response = _mapper.Map<PreOpActivity, PreOpActivityResponse>(preOpActivity);
                Log.Information(" Deleted PreOpActivity Response {@Response}", response);
            }
            else
            {
                message = DoesNotExistStr;
            }

            return true;
        }
        #region Private Methods
        private ISpecification<PreOpActivity> GetSpecification(Expression<Func<PreOpActivity, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<PreOpActivity>(expression);
            //specification.IncludeExp = p => p.Include(o => o.EmployeeRoles);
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
