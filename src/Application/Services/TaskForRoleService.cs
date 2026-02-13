using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.TaskForRole;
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
    public class TaskForRoleService : ITaskForRoleService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private BaseSpecification<TaskForRole> specification;
        private Expression<Func<TaskForRole, bool>> expression;

        private const string AlreadyExistsStr = "TaskForRole already exists";
        private const string DoesNotExistStr = "TaskForRole does not exist";
        private int pageSize = 10;
        private int pageNumber = 0;

        public TaskForRoleService(IRepositoryFactory repositoryFactory,
             IMapper mapper)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
        }

        private ISpecification<TaskForRole> GetSpecification(Expression<Func<TaskForRole, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<TaskForRole>(expression);
            specification.IncludeExp = p => p.Include(o => o.Task);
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
        public async Task<EntityResponseModel?> CreateAsync(IAuditableRequest model)
        {
            Log.Information("Create new Task {@model}", model);
            TaskForRoleResponse? Response = new();
            TaskForRole? task = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            var Request = (TaskForRoleRequest)model;
            specification = new BaseSpecification<TaskForRole>(expression);
            var existingDetails = await _repositoryFactory.GetRepository<TaskForRole>().Find(specification).Where(x => x.Id == Request.id).CountAsync();
            if (existingDetails == 0)
            {
                task = _mapper.Map<TaskForRoleRequest, TaskForRole>(Request);
                await _repositoryFactory.GetRepository<TaskForRole>().AddAsync(task);

                Response = _mapper.Map<TaskForRole, TaskForRoleResponse>(task);
                Log.Information("TaskForRole created  of {@Response}", Response);

            }
            else
            {
                message = AlreadyExistsStr;
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, message),
                Entity = task,
                EntityResponse = Response
            };
            return entityResponseModel;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            Log.Information("Deleting current Task with id {@id}", id);
            TaskForRoleResponse? Response = new();
            TaskForRole? task = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            specification = new BaseSpecification<TaskForRole>(expression);
            var existingDetails = _repositoryFactory.GetRepository<TaskForRole>().Find(specification).Where(x => x.Id == id).ToList();

            if (existingDetails.IsNullOrAny())
            {
                task = existingDetails?.FirstOrDefault();
                task.IsDeleted = true;
                await _repositoryFactory.GetRepository<TaskForRole>().UpdateAsync(task);

                Response = _mapper.Map<TaskForRole, TaskForRoleResponse>(task);
                Log.Information("Deleted TaskForRole Response {@Response}", Response);
            }
            else
            {
                message = DoesNotExistStr;
            }
            return true;
        }

        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            List<TaskForRoleResponse> Response = new();
            List<TaskForRole> tasks = new();
            expression = v => v.IsDeleted != true;
            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new TaskForRole(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<TaskForRole>().CountAsync(expression);
            Log.Information("TaskForRole count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                tasks = _repositoryFactory.GetRepository<TaskForRole>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();
                Log.Information("List of tasks from TaskForRole {@tasks}", tasks.FirstOrDefault());
                if (tasks != null)
                {
                    Response = _mapper.Map<List<TaskForRole>, List<TaskForRoleResponse>>(tasks);
                    Log.Information("List of response from TaskForRole {@Response}", Response.FirstOrDefault());
                }
            }
            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = tasks,
                EntityResponse = Response
            };
        }

        public async Task<EntityResponseModel?> UpdateAsync(IAuditableRequest model)
        {
            Log.Information("Update current Task {@model}", model);
            TaskForRoleResponse? Response = new();
            TaskForRole? tasks = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            TaskForRoleRequest Request = (TaskForRoleRequest)model;
            specification = new BaseSpecification<TaskForRole>(expression);
            var existingDetails = _repositoryFactory.GetRepository<TaskForRole>().Find(specification).Where(x => x.Id == Request.id).ToList();
            if (existingDetails.IsNullOrAny())
            {
                tasks = existingDetails?.FirstOrDefault();
                _mapper.Map(Request, tasks);
                if (await _repositoryFactory.GetRepository<TaskForRole>().UpdateAsync(tasks))
                {
                    Response = _mapper.Map<TaskForRole, TaskForRoleResponse>(tasks);
                    Log.Information("Updated TaskForRole Response {@Response}", Response);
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
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, message),
                Entity = tasks,
                EntityResponse = Response
            };
        }
    }
}
