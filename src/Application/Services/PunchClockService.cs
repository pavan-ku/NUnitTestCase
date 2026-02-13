using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EmployeeDetail;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.PunchClock;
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
    public class PunchClockService : IPunchClockService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IEmployeeDetailService _employeeDetailService;
        private BaseSpecification<PunchClock> specification;
        private Expression<Func<PunchClock, bool>> expression;
        private BaseSpecification<EmployeeDetail> employeeDetailSpecification;
        private Expression<Func<EmployeeDetail, bool>> employeeDetailExpression;

        private const string AlreadyExistsStr = "PunchClock already exists";
        private const string DoesNotExistStr = "PunchClock does not exist";

        private int pageSize = 10;
        private int pageNumber = 0;

        public PunchClockService(IRepositoryFactory repositoryFactory,
            IMapper mapper, IEmployeeDetailService employeeDetailService, IHttpContextAccessor httpContextAccessor)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;

            _employeeDetailService = employeeDetailService;
            _httpContextAccessor = httpContextAccessor;

            employeeDetailSpecification = new BaseSpecification<EmployeeDetail>(employeeDetailExpression);
            employeeDetailExpression = v => v.IsDeleted != true;
        }
        private ISpecification<PunchClock> GetSpecification(Expression<Func<PunchClock, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<PunchClock>(expression);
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
            Log.Information("Update punchclock {@model}", model);
            PunchClockResponse? Response = new();
            expression = v => v.IsDeleted != true;
            PunchClock? punchClock = new();
            specification = new BaseSpecification<PunchClock>(expression);
            var message = string.Empty;
            PunchClockOutRequest Request = (PunchClockOutRequest)model;

            var existingDetails = _repositoryFactory.GetRepository<PunchClock>().Find(specification).Where(x => x.Id == Request.id).ToList();
            if (existingDetails.IsNullOrAny())
            {
                punchClock = existingDetails?.FirstOrDefault();
                _mapper.Map(Request, punchClock);
                if (await _repositoryFactory.GetRepository<PunchClock>().UpdateAsync(punchClock))
                {
                    Response = _mapper.Map<PunchClock, PunchClockResponse>(punchClock);
                    Log.Information(" Updated Punchclock Response {@Response}", Response);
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
                Entity = punchClock,
                EntityResponse = Response
            };
        }

        public async Task<EntityResponseModel?> CreateAsync(IAuditableRequest model)
        {
            Log.Information($"Created punchclock {@model}", model);
            PunchClockResponse? Response = new();
            expression = v => v.IsDeleted != true;
            PunchClock? punchClock = new();
            specification = new BaseSpecification<PunchClock>(expression);
            EmployeeDetailResponse? employeeDetailResponse = new();
            var message = string.Empty;
            var Request = (PunchClockInRequest)model;
            var existingDetails = await _repositoryFactory.GetRepository<PunchClock>().Find(specification).Where(x => x.Id == Request.id).CountAsync();
            if (existingDetails == 0)
            {
                var userExists = _repositoryFactory.GetRepository<EmployeeDetail>().Find(employeeDetailSpecification).Where(x => x.EmployeeID == Request.EmployeeId).ToList();
                if (userExists.IsNullOrAny())
                {
                    punchClock = _mapper.Map<PunchClockInRequest, PunchClock>(Request);
                    await _repositoryFactory.GetRepository<PunchClock>().AddAsync(punchClock);

                    Response = _mapper.Map<PunchClock, PunchClockResponse>(punchClock);
                    Log.Information("Created Punch Clock Response {@Response}", Response);
                    var emp = _mapper.Map<EmployeeDetail, EmployeeDetailResponse>(userExists.Max());
                    Response.EmployeeDetails = emp;
                    Log.Information("Check the employee details", emp);
                }
                else
                {
                    message = "Enter Valid EmployeeId";
                }
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, message),
                Entity = punchClock,
                EntityResponse = Response
            };
            return entityResponseModel;
        }

        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            List<PunchClockResponse> Response = new();
            expression = v => v.IsDeleted != true;
            List<PunchClock> punchClocks = new();

            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new PunchClock(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<PunchClock>().CountAsync(expression);
            Log.Information("Punch Clock Count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                punchClocks = _repositoryFactory.GetRepository<PunchClock>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();

                if (punchClocks != null)
                {
                    Response = _mapper.Map<List<PunchClock>, List<PunchClockResponse>>(punchClocks);
                    foreach (var res in Response)
                    {
                        var emp = (List<EmployeeDetailResponse>)(await _employeeDetailService.GetAsync(FilterConditionHelper.GetInstance().GetFilterCondition("EmployeeId", res.EmployeeId.ToString()))).APIResponse.data;
                        res.EmployeeDetails = emp.FirstOrDefault();
                    }
                    Log.Information("List of Punch Clock Response {@Response}", Response);
                }
            }
            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = punchClocks,
                EntityResponse = Response
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            Log.Information("Delete values with id {@id}", id);
            PunchClockResponse? response = new();
            expression = v => v.IsDeleted != true;
            PunchClock? punchClock = new();
            specification = new BaseSpecification<PunchClock>(expression);
            var message = string.Empty;

            var existingspecilaity = _repositoryFactory.GetRepository<PunchClock>().Find(specification).Where(x => x.Id == id).ToList();

            if (existingspecilaity.IsNullOrAny())
            {
                punchClock = existingspecilaity?.FirstOrDefault();
                punchClock.IsDeleted = true;
                await _repositoryFactory.GetRepository<PunchClock>().UpdateAsync(punchClock);

                response = _mapper.Map<PunchClock, PunchClockResponse>(punchClock);
                Log.Information(" Deleted Punch Clock Response  {@Response}", response);
            }
            else
            {
                message = DoesNotExistStr;
            }

            return true;
        }
    }
}
