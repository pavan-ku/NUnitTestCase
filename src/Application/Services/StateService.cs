using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.State;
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
    public class StateService : IStateService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private BaseSpecification<States> specification;
        private Expression<Func<States, bool>> expression;

        private const string AlreadyExistsStr = "State  already exists";
        private const string DoesNotExistStr = "State  does not exist";
        private int pageSize = 10;
        private int pageNumber = 0;

        public StateService(IRepositoryFactory repositoryFactory,
            IMapper mapper)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
        }
        public async Task<EntityResponseModel?> UpdateAsync(IAuditableRequest model)
        {
            Log.Information("Update State {@model}", model);
            StateResponse? response = new();
            States? state = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            StateRequest request = (StateRequest)model;
            specification = new BaseSpecification<States>(expression);
            var existingDetails = _repositoryFactory.GetRepository<States>().Find(specification).Where(x => x.Id == request.id).ToList();

            if (existingDetails.IsNullOrAny())
            {
                state = existingDetails?.FirstOrDefault();
                state.Name = request.Name;
                if (await _repositoryFactory.GetRepository<States>().UpdateAsync(state))
                {
                    response = _mapper.Map<States, StateResponse>(state);
                    Log.Information("States Response updated {@response}", response);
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

        public async Task<EntityResponseModel?> CreateAsync(IAuditableRequest model)
        {
            Log.Information("Create New State {@model}", model);
            StateResponse? response = new();
            States? state = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            var request = (StateRequest)model;
            specification = new BaseSpecification<States>(expression);
            var existingDetails = await _repositoryFactory.GetRepository<States>().Find(specification).Where(x => x.Id == request.id).CountAsync();
            if (existingDetails == 0)
            {
                state = _mapper.Map<StateRequest, States>(request);
                await _repositoryFactory.GetRepository<States>().AddAsync(state);

                response = _mapper.Map<States, StateResponse>(state);
                Log.Information("States created of {@Response}", response);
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

        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            List<StateResponse> Response = new();
            List<States> details = new();
            expression = v => v.IsDeleted != true;
            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new States(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<States>().CountAsync(expression);
            Log.Information("States count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                details = _repositoryFactory.GetRepository<States>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();
                Log.Information("List of States details {@details}", details.FirstOrDefault());

                if (details != null)
                {
                    Response = _mapper.Map<List<States>, List<StateResponse>>(details);
                    Log.Information("List of States response {@Response}", Response.FirstOrDefault());
                }
            }
            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = details,
                EntityResponse = Response
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            Log.Information("Delete State with id {@id}", id);
            StateResponse? response = new();
            States? state = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            specification = new BaseSpecification<States>(expression);
            var existingDetails = _repositoryFactory.GetRepository<States>().Find(specification).Where(x => x.Id == id).ToList();

            if (existingDetails.IsNullOrAny())
            {
                state = existingDetails.FirstOrDefault();
                state.IsDeleted = true;
                await _repositoryFactory.GetRepository<States>().UpdateAsync(state);

                response = _mapper.Map<States, StateResponse>(state);
                Log.Information("Deleted States response {@Response}", response);
            }
            else
            {
                message = DoesNotExistStr;
            }
            return true;
        }
        #region Private Methods
        private ISpecification<States> GetSpecification(Expression<Func<States, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<States>(expression);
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