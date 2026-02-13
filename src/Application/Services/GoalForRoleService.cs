using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.GoalForRole;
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
    public class GoalForRoleService : IGoalForRoleService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private BaseSpecification<GoalsForRole> specification;
        private Expression<Func<GoalsForRole, bool>> expression;

        private const string AlreadyExistsStr = "GoalforRole already exists";
        private const string DoesNotExistStr = "GoalforRole does not exist";

        private int pageSize = 10;
        private int pageNumber = 0;

        public GoalForRoleService(IRepositoryFactory repositoryFactory,
            IMapper mapper)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
        }

        public async Task<EntityResponseModel> UpdateAsync(IAuditableRequest model)
        {
            Log.Information("Update GoalforRole {@model}", model);
            GoalsForRoleResponse response = null;
            GoalsForRole goalsForRole = null;
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            GoalsForRoleRequest request = (GoalsForRoleRequest)model;
            specification = new BaseSpecification<GoalsForRole>(expression);
            var existingDevice = _repositoryFactory.GetRepository<GoalsForRole>().Find(specification).Where(x => x.Id == request.id).ToList();

            if (existingDevice.IsNullOrAny())
            {
                goalsForRole = existingDevice.FirstOrDefault();
                _mapper.Map(request, goalsForRole);
                if (await _repositoryFactory.GetRepository<GoalsForRole>().UpdateAsync(goalsForRole))
                {
                    response = _mapper.Map<GoalsForRole, GoalsForRoleResponse>(goalsForRole);
                    Log.Information("Updated GoalforRole Response {@response}", response);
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
                Entity = goalsForRole,
                EntityResponse = response
            };
        }

        public async Task<EntityResponseModel> CreateAsync(IAuditableRequest model)
        {
            Log.Information("Create New GoalForRole {@model}", model);

            GoalsForRoleResponse? response = new();
            GoalsForRole goalsForRole = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            var request = (GoalsForRoleRequest)model;
            specification = new BaseSpecification<GoalsForRole>(expression);
            var existingDevice = await _repositoryFactory.GetRepository<GoalsForRole>().Find(specification).Where(x => x.Id == request.id).CountAsync();
            if (existingDevice == 0)
            {
                goalsForRole = _mapper.Map<GoalsForRoleRequest, GoalsForRole>(request);
                await _repositoryFactory.GetRepository<GoalsForRole>().AddAsync(goalsForRole);

                response = _mapper.Map<GoalsForRole, GoalsForRoleResponse>(goalsForRole);
                Log.Information("  Created GoalForRole of {@response}", response);
            }
            else
            {
                message = AlreadyExistsStr;
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(response, message),
                Entity = goalsForRole,
                EntityResponse = response
            };
            return entityResponseModel;
        }

        public async Task<EntityResponseModel> GetAsync(FilterCondition? filterCondition = null)
        {
            List<GoalsForRoleResponse> response = new();
            List<GoalsForRole> goalsForRoles = new();
            expression = v => v.IsDeleted != true;

            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new GoalsForRole(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<GoalsForRole>().CountAsync(expression);
            Log.Information("GoalsForRole Count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                goalsForRoles = _repositoryFactory.GetRepository<GoalsForRole>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();

                if (goalsForRoles != null)
                {
                    response = _mapper.Map<List<GoalsForRole>, List<GoalsForRoleResponse>>(goalsForRoles);
                    Log.Information("List of GoalsForRole response {@response}", response);
                }
            }

            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(response, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = goalsForRoles,
                EntityResponse = response
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            Log.Information("Delete GoalForRole with id {@id}", id);

            GoalsForRoleResponse response = new();
            GoalsForRole? goalsForRole = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            specification = new BaseSpecification<GoalsForRole>(expression);
            var existingDevice = _repositoryFactory.GetRepository<GoalsForRole>().Find(specification).Where(x => x.Id == id).ToList();

            if (existingDevice.IsNullOrAny())
            {
                goalsForRole = existingDevice.FirstOrDefault();
                goalsForRole.IsDeleted = true;
                await _repositoryFactory.GetRepository<GoalsForRole>().UpdateAsync(goalsForRole);

                response = _mapper.Map<GoalsForRole, GoalsForRoleResponse>(goalsForRole);
                Log.Information(" Deleted GoalForRole response {@response}", response);
            }
            else
            {
                message = DoesNotExistStr;
            }
            return true;
        }
        #region Private Methods
        private ISpecification<GoalsForRole> GetSpecification(Expression<Func<GoalsForRole, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<GoalsForRole>(expression);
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
