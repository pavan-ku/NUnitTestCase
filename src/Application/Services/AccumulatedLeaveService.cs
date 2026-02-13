using AutoMapper;
using Naava.Application.DTO.AccumulatedLeave;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.PunchClock;
using Naava.Application.Helpers;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.Core.Entities;
using Naava.Infrastructure.Repository.Interfaces;
using Naava.Infrastructure.Specifications;
using Naava.Infrastructure.Specifications.Interfaces;
using System.Linq.Expressions;


namespace Naava.Application.Services
{
    public class AccumulatedLeaveService : IAccumulatedLeaveService
    {
        private readonly IMapper _mapper;
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IPunchClockService _punchClockService;
        private readonly ITimeOffService _timeOffService;

        private Expression<Func<AccumulatedLeave, bool>> expression;
        private BaseSpecification<AccumulatedLeave> specification;

        private int pageSize = 10;
        private int pageNumber = 0;

        public AccumulatedLeaveService(IRepositoryFactory repositoryFactory,
            IMapper mapper, IPunchClockService punchClockService, ITimeOffService timeOffService)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
            _punchClockService = punchClockService;
            _timeOffService = timeOffService;
        }

        private ISpecification<AccumulatedLeave> GetSpecification(Expression<Func<AccumulatedLeave, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<AccumulatedLeave>(expression);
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

        public Task<bool> DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<EntityResponseModel> GetAsync(FilterCondition? filterCondition = null)
        {
            List<AccumulatedLeaveResponse> Response = new();
            List<AccumulatedLeave> details = new();
            expression = v => v.IsDeleted != true;
            AccumulatedLeaveRequest Request = new AccumulatedLeaveRequest();
            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new AccumulatedLeave(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<AccumulatedLeave>().CountAsync(expression);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);

            if (count != 0)
            {
                details = _repositoryFactory.GetRepository<AccumulatedLeave>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();

                if (details != null)
                {
                    await CreateAsync();
                    Response = _mapper.Map<List<AccumulatedLeave>, List<AccumulatedLeaveResponse>>(details);
                }
            }
            else
            {
                await CreateAsync();
                details = _repositoryFactory.GetRepository<AccumulatedLeave>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();
                Response = _mapper.Map<List<AccumulatedLeave>, List<AccumulatedLeaveResponse>>(details);
            }

            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = details,
                EntityResponse = Response
            };
        }

        public async Task<EntityResponseModel> CreateAsync()
        {
            List<AccumulatedLeaveResponse> Response = new List<AccumulatedLeaveResponse>();
            List<AccumulatedLeave> accumulatedLeave = new List<AccumulatedLeave>();
            var punchClock = (List<PunchClockResponse>)(await _punchClockService.GetAsync()).APIResponse.data;
            DateTime currentDate = DateTime.UtcNow.Date;
            double accumulatedTime = 0.0;
            specification = new BaseSpecification<AccumulatedLeave>(expression);
            var message = string.Empty;
            var punchesByEmployee = punchClock.GroupBy(punch => punch.EmployeeId);

            foreach (var punch in punchesByEmployee)
            {
                var sorted = punch.OrderBy(p => p.clockIn).ToList();
                DateTime weekStart = currentDate.AddDays(DayOfWeek.Monday - currentDate.DayOfWeek);
                DateTime weekEnd = weekStart.AddDays(4);

                var punchesWithinWeek = sorted.Where(p => p.clockIn.Date >= weekStart && p.clockOut.Date <= weekEnd).ToList();

                var weekHours = punchesWithinWeek.Sum(p => (p.clockOut - p.clockIn).TotalHours) + accumulatedTime;
                var employeeId = sorted.FirstOrDefault()?.EmployeeDetails.EmployeeId;

                Expression<Func<AccumulatedLeave, bool>> expression = v => v.IsDeleted != true;
                accumulatedLeave = _repositoryFactory.GetRepository<AccumulatedLeave>().Find(GetSpecification(expression)).ToList();
                var filterbyid = accumulatedLeave.Where(x => x.EmployeeId == employeeId).ToList();

                if (filterbyid.Any())
                {
                    foreach (var fbid in filterbyid)
                    {
                        TimeSpan totalHours = TimeSpan.FromHours(weekHours);

                        if (totalHours >= TimeSpan.FromHours(43.33))
                        {
                            fbid.TotalAccumulatedTimeOff = 1;
                            accumulatedTime = (totalHours - TimeSpan.FromHours(43.33)).TotalHours;
                        }
                        else
                        {
                            accumulatedTime = 0.0;
                            fbid.TotalAccumulatedTimeOff = 0;
                        }

                        foreach (var leave in accumulatedLeave)
                        {
                            fbid.TotalAccumulatedAttendance = weekHours.ToString();
                            fbid.TotalAccumulatedTimeOff = leave.TotalAccumulatedTimeOff;
                            fbid.EmployeeId = employeeId;
                            fbid.UtilizedTimeOff = leave.UtilizedTimeOff;
                            Response = _mapper.Map<List<AccumulatedLeave>, List<AccumulatedLeaveResponse>>(accumulatedLeave);
                        }
                    }
                }
                else
                {
                    AccumulatedLeaveResponse res = null;

                    if (!Response.Any(r => r.EmployeeId == employeeId))
                    {
                        res = new AccumulatedLeaveResponse();
                        res.TotalAccumulatedAttendance = weekHours.ToString();
                        res.EmployeeId = employeeId;
                        res.UtilizedTimeOff = 0;

                        TimeSpan totalHours = TimeSpan.FromHours(weekHours);

                        if (totalHours >= TimeSpan.FromHours(43.33))
                        {
                            res.TotalAccumulatedTimeOff = 1;
                            accumulatedTime = (totalHours - TimeSpan.FromHours(43.33)).TotalHours;
                        }
                        else
                        {
                            accumulatedTime = 0.0;
                            res.TotalAccumulatedTimeOff = 0;
                        }

                        Response.Add(res);
                    }
                    AccumulatedLeave req = new();
                    req.TotalAccumulatedAttendance = res.TotalAccumulatedAttendance;
                    req.TotalAccumulatedTimeOff = res.TotalAccumulatedTimeOff;
                    req.EmployeeId = employeeId;
                    req.UtilizedTimeOff = res.UtilizedTimeOff;
                    await _repositoryFactory.GetRepository<AccumulatedLeave>().AddAsync(req);
                    accumulatedLeave.Add(req);
                }
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, message),
                Entity = accumulatedLeave,
                EntityResponse = Response
            };
            return entityResponseModel;
        }

        public async Task<EntityResponseModel> UpdateAsync(IAuditableRequest model)
        {
            AccumulatedLeaveResponse Response = new AccumulatedLeaveResponse();
            AccumulatedLeave details = new();
            var message = string.Empty;

            var existingDetail = _repositoryFactory.GetRepository<AccumulatedLeave>().Find(specification).Where(x => x.EmployeeId == details.EmployeeId).ToList();

            details = existingDetail.FirstOrDefault();
            var timeoff = _repositoryFactory.GetRepository<TimeOff>().Find(a => a.EmployeeId == details.EmployeeId);

            var timeoffFilter = timeoff.Where(s => s.Status == "Approved");
            if (timeoffFilter != null)
            {
                decimal appliedLeave = timeoff.Where(x => (x.EndTime - x.StartTime) <= TimeSpan.FromHours(9) && x.StartDate == x.EndDate).Count();
                if (details != null)
                {
                    for (decimal i = 1; i <= appliedLeave; i++)
                    {
                        if (appliedLeave <= details.TotalAccumulatedTimeOff)
                        {
                            details.TotalAccumulatedTimeOff--;
                            details.UtilizedTimeOff++;
                        }
                        else
                        {
                            message = "You Don't Have Enough Leave Balance";
                        }
                    }
                }
            }
            else
            {
                message = "No Leave Balance Available !!";
            }
            if (await _repositoryFactory.GetRepository<AccumulatedLeave>().UpdateAsync(details))
            {
                Response = _mapper.Map<AccumulatedLeave, AccumulatedLeaveResponse>(details);
            }
            else
            {
                //Failed to Update
                message = "Failed to Update";
            };

            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, message),
                Entity = details,
                EntityResponse = Response
            };
        }

        public Task<EntityResponseModel> CreateAsync(IAuditableRequest model)
        {
            throw new NotImplementedException();
        }
    }
}
