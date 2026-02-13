using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.BusinessStates;
using Naava.Application.DTO.EntityResponse;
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
    public class BusinessStateService : IBusinessStateService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private Expression<Func<BusinessStates, bool>> expression;
        private BaseSpecification<BusinessStates> specification;

        private const string AlreadyExistsStr = "BusinessStates category already exists";
        private const string DoesNotExistStr = "BusinessStates category does not exist";

        private int pageSize = 10;
        private int pageNumber = 0;

        public BusinessStateService(IRepositoryFactory repositoryFactory,
            IMapper mapper)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
        }

        public async Task<EntityResponseModel> UpdateAsync(IAuditableRequest model)
        {
            Log.Information("Update State {@model}", model);
            BusinessStatesResponse response = null;
            BusinessStates state = null;
            var message = string.Empty;
            expression = v => v.IsDeleted != true;
            BusinessStatesRequest request = (BusinessStatesRequest)model;
            specification = new BaseSpecification<BusinessStates>(expression);
            var existingDevice = _repositoryFactory.GetRepository<BusinessStates>().Find(specification).Where(x => x.Id == request.id).ToList();

            if (existingDevice.IsNullOrAny())
            {
                state = existingDevice.FirstOrDefault();
                state.Name = request.Name;
                if (await _repositoryFactory.GetRepository<BusinessStates>().UpdateAsync(state))
                {

                    response = _mapper.Map<BusinessStates, BusinessStatesResponse>(state);
                    Log.Information(" Updated State Responses {@response}", response);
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
                Entity = state,
                EntityResponse = response
            };
        }

        public async Task<EntityResponseModel> CreateAsync(IAuditableRequest model)
        {
            Log.Information("Create New State {@model}", model);
            BusinessStatesResponse? response = new();
            BusinessStates state = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            var request = (BusinessStatesRequest)model;
            specification = new BaseSpecification<BusinessStates>(expression);
            var existingDevice = await _repositoryFactory.GetRepository<BusinessStates>().Find(specification).Where(x => x.Id == request.id).CountAsync();
            if (existingDevice == 0)
            {
                state = _mapper.Map<BusinessStatesRequest, BusinessStates>(request);
                await _repositoryFactory.GetRepository<BusinessStates>().AddAsync(state);

                response = _mapper.Map<BusinessStates, BusinessStatesResponse>(state);
                Log.Information("BusinessStates Created of {@response}", response);
            }
            else
            {
                message = AlreadyExistsStr;
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(response, message),
                Entity = state,
                EntityResponse = response
            };
            return entityResponseModel;
        }

        public async Task<EntityResponseModel> GetAsync(FilterCondition? filterCondition = null)
        {
            List<BusinessStatesResponse> responses = new();
            List<BusinessStates> state = new();
            expression = v => v.IsDeleted != true;
            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new BusinessStates(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<BusinessStates>().CountAsync(expression);
            Log.Information("Business States Count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                state = _repositoryFactory.GetRepository<BusinessStates>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();

                if (state != null)
                {
                    responses = _mapper.Map<List<BusinessStates>, List<BusinessStatesResponse>>(state);
                    Log.Information("List of Business States Responses {@responses}", responses);
                }
            }

            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(responses, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = state,
                EntityResponse = responses
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            Log.Information("Delete BusinessStates with id {@id}", id);

            BusinessStatesResponse? response = new();
            BusinessStates? state = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            specification = new BaseSpecification<BusinessStates>(expression);
            var existingDevice = _repositoryFactory.GetRepository<BusinessStates>().Find(specification).Where(x => x.Id == id).ToList();

            if (existingDevice.IsNullOrAny())
            {
                state = existingDevice.FirstOrDefault();
                state.IsDeleted = true;
                await _repositoryFactory.GetRepository<BusinessStates>().UpdateAsync(state);

                response = _mapper.Map<BusinessStates, BusinessStatesResponse>(state);
                Log.Information(" Deleted Business States Response {@responses}", response);
            }
            else
            {
                message = DoesNotExistStr;
            }
            return true;
        }
        #region Private Methods
        private ISpecification<BusinessStates> GetSpecification(Expression<Func<BusinessStates, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<BusinessStates>(expression);
            //specification.IncludeExp = p => p.Include(o => o.Addresses);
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
