using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.SetGoal;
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
    public class SetGoalService : ISetGoalService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private BaseSpecification<SetGoal> specification;
        private Expression<Func<SetGoal, bool>> expression;

        private const string AlreadyExistsStr = "SetGoal already exists";
        private const string DoesNotExistStr = "SetGoal does not exist";
        private int pageSize = 10;
        private int pageNumber = 0;

        public SetGoalService(IRepositoryFactory repositoryFactory,
             IMapper mapper)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
        }

        private ISpecification<SetGoal> GetSpecification(Expression<Func<SetGoal, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<SetGoal>(expression);
            specification.IncludeExp = p => p.Include(o => o.GoalsForRole);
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
            Log.Information("Create new setting Goal to Employee {@model}", model);
            SetGoalResponse? Response = new();
            SetGoal? goal = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            var Request = (SetGoalRequest)model;
            specification = new BaseSpecification<SetGoal>(expression);
            var existingsgoal = await _repositoryFactory.GetRepository<SetGoal>().Find(specification).Where(x => x.Id == Request.id).CountAsync();
            if (existingsgoal == 0)
            {
                goal = _mapper.Map<SetGoalRequest, SetGoal>(Request);
                await _repositoryFactory.GetRepository<SetGoal>().AddAsync(goal);

                Response = _mapper.Map<SetGoal, SetGoalResponse>(goal);
                Log.Information("SetGoal created of {@Response}", Response);
            }
            else
            {
                message = AlreadyExistsStr;
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, message),
                Entity = goal,
                EntityResponse = Response
            };
            return entityResponseModel;
        }

        public Task<bool> DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            List<SetGoalResponse> Response = new();
            List<SetGoal> goals = new();
            expression = v => v.IsDeleted != true;
            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new SetGoal(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<SetGoal>().CountAsync(expression);
            Log.Information("SetGoal count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                goals = _repositoryFactory.GetRepository<SetGoal>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();
                Log.Information("List of goals from SetGoal {@goals}", goals.FirstOrDefault());
                if (goals != null)
                {
                    Response = _mapper.Map<List<SetGoal>, List<SetGoalResponse>>(goals);
                    Log.Information("List of SetGoal Response {@Response}", Response.FirstOrDefault());
                }
            }
            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = goals,
                EntityResponse = Response
            };
        }

        public async Task<EntityResponseModel?> UpdateAsync(IAuditableRequest model)
        {
            Log.Information("Update current setGoal {@model}", model);
            SetGoalResponse? Response = new();
            SetGoal? goal = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            SetGoalRequest Request = (SetGoalRequest)model;
            specification = new BaseSpecification<SetGoal>(expression);
            var existingDetails = _repositoryFactory.GetRepository<SetGoal>().Find(specification).Where(x => x.Id == Request.id).ToList();
            if (existingDetails.IsNullOrAny())
            {
                goal = existingDetails?.FirstOrDefault();
                _mapper.Map(Request, goal);
                if (await _repositoryFactory.GetRepository<SetGoal>().UpdateAsync(goal))
                {
                    Response = _mapper.Map<SetGoal, SetGoalResponse>(goal);
                    Log.Information("Updated SetGoal Response {@Response}", Response);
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
                Entity = goal,
                EntityResponse = Response
            };
        }

        public async Task<EntityResponseModel> FequencyWiselistAsync(string EmployeeId)
        {
            Log.Information("Fetching frequency-wise list for Employee with ID: {EmployeeId}", EmployeeId);
            List<PerfromanceGoalResponse> List = new();
            List<SetGoal> goals = new();
            List<PerformanceGoal> goals1 = new();

            expression = v => v.IsDeleted != true && v.EmployeeId == EmployeeId;
            var sortField = "none";
            var sortOrder = 1;
            goals = _repositoryFactory.GetRepository<SetGoal>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();
            Log.Information("List of goals from FequencyWiselistAsync {@goals}", goals);

            foreach (var goal in goals)
            {
                var perGoal = new PerformanceGoal();
                if (goal.Frequency == "Quarterly")
                {
                    var value = goal.GoalValue / 4;
                    perGoal.Q1 = value;
                    perGoal.Q2 = value;
                    perGoal.Q3 = value;
                    perGoal.Q4 = value;
                    perGoal.Anual = goal.GoalValue;
                    perGoal.PerformanceGoalId = goal.GoalsForRoleId;
                    perGoal.description = goal.GoalsForRole.GoalDescription;
                    goals1.Add(perGoal);
                }
                if (goal.Frequency == "Yearly")
                {
                    perGoal.Anual = goal.GoalValue;
                    perGoal.PerformanceGoalId = goal.GoalsForRoleId;
                    goals1.Add(perGoal);
                }
                if (goal.Frequency == "HalfYearly")
                {
                    var value = goal.GoalValue / 2;
                    perGoal.H1 = value;
                    perGoal.Anual = goal.GoalValue;
                    perGoal.PerformanceGoalId = goal.GoalsForRoleId;
                    goals1.Add(perGoal);
                }
            }
            Log.Information("Fetched frequency-wise list for Employee with ID: {EmployeeId}", EmployeeId);
            List = _mapper.Map<List<PerformanceGoal>, List<PerfromanceGoalResponse>>(goals1);
            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(List),
                Entity = goals1,
                EntityResponse = List
            };
        }
    }
}
