using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.CareSchedule;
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
    public class CareScheduleService : ICareScheduleService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private Expression<Func<CareSchedule, bool>> expression;
        private Expression<Func<User, bool>> userExpression;
        private BaseSpecification<CareSchedule> specification;
        private BaseSpecification<User> userSpecification;

        private const string AlreadyExistsStr = "Care Schedule already exists";
        private const string DoesNotExistStr = "Care schedule does not exist";

        private int pageSize = 10;
        private int pageNumber = 0;
        public CareScheduleService(IRepositoryFactory repositoryFactory,
             IMapper mapper)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
        }

        private ISpecification<CareSchedule> GetSpecification(Expression<Func<CareSchedule, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<CareSchedule>(expression);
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
        public async Task<EntityResponseModel> CreateAsync(IAuditableRequest[] model)
        {
            Log.Information("Create new Holiday{@model}", model);
            CareScheduleResponse? Response = null;
            CareSchedule schedule = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;

            foreach (var item in model)
            {
                var Request = (CareScheduleRequest)item;
                specification = new BaseSpecification<CareSchedule>(expression);
                var existingschedule = await _repositoryFactory.GetRepository<CareSchedule>().Find(specification).Where(x => x.Id == Request.id).CountAsync();
                if (existingschedule == 0)
                {
                    schedule = _mapper.Map<CareScheduleRequest, CareSchedule>(Request);
                    await _repositoryFactory.GetRepository<CareSchedule>().AddAsync(schedule);

                    Response = _mapper.Map<CareSchedule, CareScheduleResponse>(schedule);
                    Log.Information("Created Holiday Responses {@Response}", Response);
                }
                else
                {
                    message = AlreadyExistsStr;
                }
            }
            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, message),
                Entity = schedule,
                EntityResponse = Response
            };
            return entityResponseModel;
        }

        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            List<CareScheduleResponse> Response = new();
            List<CareSchedule> schedules = new();
            expression = v => v.IsDeleted != true;

            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new CareSchedule(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<CareSchedule>().CountAsync(expression);
            Log.Information("CareSchedule Count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                schedules = _repositoryFactory.GetRepository<CareSchedule>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();

                if (schedules != null)
                {
                    Response = _mapper.Map<List<CareSchedule>, List<CareScheduleResponse>>(schedules);
                    Log.Information("List of CareSchedule Responses {@Response}", Response);
                }
            }
            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = schedules,
                EntityResponse = Response
            };
        }
        public Task<bool> DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<EntityResponseModel?> UpdateAsync(IAuditableRequest model)
        {
            throw new NotImplementedException();
        }

        public Task<EntityResponseModel?> CreateAsync(IAuditableRequest model)
        {
            throw new NotImplementedException();
        }

        public async Task<EntityResponseModel> UpsertAsync(IAuditableRequest[] requests)
        {
            Log.Information("Create Vob {@request}", requests);
            List<CareScheduleResponse>? responses = new();
            CareScheduleResponse? Response = new();
            CareSchedule? careSchedule = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            foreach (var request in requests)
            {
                var Request = (CareScheduleRequest)request;
                specification = new BaseSpecification<CareSchedule>(expression);
                var existingcareshedule = _repositoryFactory.GetRepository<CareSchedule>().Find(specification).Where(x => (x.Id == Request.id) && (x.UserId == Request.userId)).ToList();
                userExpression = v => v.IsDeleted != true;
                userSpecification = new BaseSpecification<User>(userExpression);
                var existinguser = _repositoryFactory.GetRepository<User>().Find(userSpecification).Where(x => x.Id == Request.userId).FirstOrDefault();
                if (existinguser == null)
                {
                    message = "provide existing user";
                }
                else
                {
                    if (existingcareshedule.IsNullOrAny())
                    {
                        careSchedule = existingcareshedule.FirstOrDefault();
                        _mapper.Map(Request, careSchedule);
                        if (await _repositoryFactory.GetRepository<CareSchedule>().UpdateAsync(careSchedule))
                        {
                            Response = _mapper.Map<CareSchedule, CareScheduleResponse>(careSchedule);
                            responses.Add(Response);
                            Log.Information("Updated CareSchedule {@Response}", Response);
                        }
                        else
                        {
                            //Failed to Update
                            message = "Failed to Update";
                        };

                    }
                    else
                    {
                        careSchedule = _mapper.Map<CareScheduleRequest, CareSchedule>(Request);
                        await _repositoryFactory.GetRepository<CareSchedule>().AddAsync(careSchedule);
                        Response = _mapper.Map<CareSchedule, CareScheduleResponse>(careSchedule);
                        responses.Add(Response);
                        Log.Information("Created CareSchedule  {@Response}", Response);
                    }
                }
            }

            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(responses, message),
                Entity = careSchedule,
                EntityResponse = Response
            };
        }
    }
}