using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EmployeeDetail;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.TimeOff;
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
    public class TimeOffService : ITimeOffService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private readonly IEmployeeDetailService _employeeDetailService;
        private BaseSpecification<TimeOff> specification;
        private Expression<Func<TimeOff, bool>> expression;

        private const string AlreadyExistsStr = "TimeOff already exists";
        private const string DoesNotExistStr = "TimeOff does not exist";
        private int pageSize = 10;
        private int pageNumber = 0;

        public TimeOffService(IRepositoryFactory repositoryFactory,
            IMapper mapper, IEmployeeDetailService employeeDetailService)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
            _employeeDetailService = employeeDetailService;
        }

        private ISpecification<TimeOff> GetSpecification(Expression<Func<TimeOff, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<TimeOff>(expression);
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

        public async Task<EntityResponseModel?> UpdateAsync(IAuditableRequest model)
        {
            Log.Information("Update timeoff {@model}", model);
            TimeOffResponse? Response = new();
            TimeOff? timeOff = new();
            AccumulatedLeave accumulated = new();
            var message = string.Empty;
            expression = v => v.IsDeleted != true;
            TimeOffRequest Request = (TimeOffRequest)model;
            specification = new BaseSpecification<TimeOff>(expression);
            var existingDetail = _repositoryFactory.GetRepository<TimeOff>().Find(specification).Where(x => x.Id == Request.id).ToList();

            if (existingDetail.IsNullOrAny())
            {
                timeOff = existingDetail?.FirstOrDefault();
                _mapper.Map(Request, timeOff);
                if (await _repositoryFactory.GetRepository<TimeOff>().UpdateAsync(timeOff))
                {
                    Response = _mapper.Map<TimeOff, TimeOffResponse>(timeOff);
                    accumulated.EmployeeId = timeOff.EmployeeId;
                    accumulated.TotalAccumulatedAttendance = "";
                    accumulated.TotalAccumulatedTimeOff = (decimal?)0.00;
                    await _repositoryFactory.GetRepository<AccumulatedLeave>().UpdateAsync(accumulated);
                    Log.Information("Updated TimeOff Response {@Response}", Response);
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
                Entity = timeOff,
                EntityResponse = Response
            };
        }

        public async Task<EntityResponseModel?> CreateAsync(IAuditableRequest model)
        {
            Log.Information("Create Timeoff values {@mode}", model);
            TimeOffResponse? Response = new();
            TimeOff? timeOff = new();
            var message = string.Empty;
            expression = v => v.IsDeleted != true;
            var Request = (TimeOffRequest)model;
            specification = new BaseSpecification<TimeOff>(expression);
            var existingDetails = await _repositoryFactory.GetRepository<TimeOff>().Find(specification).Where(x => x.Id == Request.id).CountAsync();
            if (existingDetails == 0)
            {
                timeOff = _mapper.Map<TimeOffRequest, TimeOff>(Request);
                await _repositoryFactory.GetRepository<TimeOff>().AddAsync(timeOff);

                Response = _mapper.Map<TimeOff, TimeOffResponse>(timeOff);
                Log.Information("TimeOff created of {@Response}", Response);
            }
            else
            {
                message = AlreadyExistsStr;
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, message),
                Entity = timeOff,
                EntityResponse = Response
            };
            return entityResponseModel;
        }

        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            List<TimeOffResponse> Response = new();
            List<TimeOff> details = new();

            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new TimeOff(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<TimeOff>().CountAsync(expression);
            Log.Information("TimeOff count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                details = _repositoryFactory.GetRepository<TimeOff>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();
                Log.Information("List of TimeOff details {@details}", details.FirstOrDefault());
                if (details != null)
                {
                    Response = _mapper.Map<List<TimeOff>, List<TimeOffResponse>>(details);
                    Log.Information("List of TimeOff Response {@Response}", Response.FirstOrDefault());
                    foreach (var res in Response)
                    {
                        var emp = (List<EmployeeDetailResponse>)(await _employeeDetailService.GetAsync(FilterConditionHelper.GetInstance().GetFilterCondition("EmployeeId", res.EmployeeId))).APIResponse.data;
                        res.detailResponse = emp.FirstOrDefault();
                    }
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
            Log.Information("Delete Timeoff with id  {@id}", id);
            TimeOffResponse? response = new();
            TimeOff? timeOff = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            specification = new BaseSpecification<TimeOff>(expression);
            var existingDetails = _repositoryFactory.GetRepository<TimeOff>().Find(specification).Where(x => x.Id == id).ToList();

            if (existingDetails.IsNullOrAny())
            {
                timeOff = existingDetails?.FirstOrDefault();
                timeOff.IsDeleted = true;
                await _repositoryFactory.GetRepository<TimeOff>().UpdateAsync(timeOff);

                response = _mapper.Map<TimeOff, TimeOffResponse>(timeOff);
                Log.Information("Deleted TimeOff Response {@Response}", response);
            }
            else
            {
                message = DoesNotExistStr;
            }
            return true;
        }
    }
}
