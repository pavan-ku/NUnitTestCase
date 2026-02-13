using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.Holiday;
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
    public class HolidayService : IHolidayService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private BaseSpecification<Holiday> specification;
        private Expression<Func<Holiday, bool>> expression;

        private const string AlreadyExistsStr = "Holiday already exists";
        private const string DoesNotExistStr = "Holiday does not exist";

        private int pageSize = 10;
        private int pageNumber = 0;
        public HolidayService(IRepositoryFactory repositoryFactory,
             IMapper mapper)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
        }

        private ISpecification<Holiday> GetSpecification(Expression<Func<Holiday, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<Holiday>(expression);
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

        public async Task<EntityResponseModel> CreateAsync(IAuditableRequest models)
        {
            Log.Information("Create new Holiday{@model}", models);
            HolidayResponse? Response = null;
            Holiday holiday = null;
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            var Request = (HolidayRequest)models;
            specification = new BaseSpecification<Holiday>(expression);
            var existingholiday = await _repositoryFactory.GetRepository<Holiday>().Find(specification).Where(x => x.Id == Request.id).CountAsync();
            if (existingholiday == 0)
            {
                holiday = _mapper.Map<HolidayRequest, Holiday>(Request);
                await _repositoryFactory.GetRepository<Holiday>().AddAsync(holiday);

                Response = _mapper.Map<Holiday, HolidayResponse>(holiday);
                Log.Information(" Created Holiday of {@Response}", Response);
            }
            else
            {
                message = AlreadyExistsStr;
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, message),
                Entity = holiday,
                EntityResponse = Response
            };
            return entityResponseModel;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            Log.Information("Delete current Holiday with id {@id}", id);
            HolidayResponse Response = null;
            Holiday holiday = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            specification = new BaseSpecification<Holiday>(expression);
            var existingHoliday = _repositoryFactory.GetRepository<Holiday>().Find(specification).Where(x => x.Id == id).ToList();

            if (existingHoliday.IsNullOrAny())
            {
                holiday = existingHoliday.FirstOrDefault();
                holiday.IsDeleted = true;
                await _repositoryFactory.GetRepository<Holiday>().UpdateAsync(holiday);

                Response = _mapper.Map<Holiday, HolidayResponse>(holiday);
                Log.Information("Delete  Holiday Response {@Response}", Response);
            }
            else
            {
                message = DoesNotExistStr;
            }
            return true;
        }

        public async Task<EntityResponseModel> GetAsync(FilterCondition? filterCondition = null)
        {
            List<HolidayResponse> Response = new();
            List<Holiday> holidays = new();
            expression = v => v.IsDeleted != true;
            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new Holiday(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<Holiday>().CountAsync(expression);
            Log.Information("Holiday Count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                holidays = _repositoryFactory.GetRepository<Holiday>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();

                if (holidays != null)
                {
                    Response = _mapper.Map<List<Holiday>, List<HolidayResponse>>(holidays);
                    Log.Information("List of Holiday Response {@Response}", Response);
                }
            }
            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = holidays,
                EntityResponse = Response
            };
        }

        public async Task<EntityResponseModel> UpdateAsync(IAuditableRequest model)
        {
            Log.Information("Update current Holiday {@model}", model);
            HolidayResponse Response = null;
            Holiday holiday = null;
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            HolidayRequest Request = (HolidayRequest)model;
            specification = new BaseSpecification<Holiday>(expression);
            var existingHoliday = _repositoryFactory.GetRepository<Holiday>().Find(specification).Where(x => x.Id == Request.id).ToList();
            if (existingHoliday.IsNullOrAny())
            {
                holiday = existingHoliday.FirstOrDefault();
                holiday.Year = Request.year;
                holiday.CalenderDate = Request.calenderDate;
                holiday.Description = Request.description;
                if (await _repositoryFactory.GetRepository<Holiday>().UpdateAsync(holiday))
                {
                    Response = _mapper.Map<Holiday, HolidayResponse>(holiday);
                    Log.Information("Updated Holiday Response {@Response}", Response);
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
                Entity = holiday,
                EntityResponse = Response
            };
        }

        public async Task<EntityResponseModel> Create(IAuditableRequest[] models)
        {
            Log.Information("Creating FedaralHolidays of the Year {@model}", models);
            HolidayResponse? Response = null;
            Holiday holiday = null;
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            foreach (var model in models)
            {
                var Request = (HolidayRequest)model;
                specification = new BaseSpecification<Holiday>(expression);
                var existingyear = _repositoryFactory.GetRepository<Holiday>().Find(specification).Where(x => x.Id == Request.year).ToList();
                if (!existingyear.IsNullOrAny())
                {
                    holiday = _mapper.Map<HolidayRequest, Holiday>(Request);
                    await _repositoryFactory.GetRepository<Holiday>().AddAsync(holiday);

                    Response = _mapper.Map<Holiday, HolidayResponse>(holiday);
                    Log.Information("Created FedaralHolidays of the Year {@Response}", Response);
                }
                else
                {
                    message = AlreadyExistsStr;
                }
            }
            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, message),
                Entity = holiday,
                EntityResponse = Response
            };
            return entityResponseModel;
        }

        public Task<EntityResponseModel> GetFederalHolidays(int year)
        {
            Log.Information("Generating Fedaral Holiday of Year {@year}", year);
            HolidayRequest[] holidays = new HolidayRequest[6];
            for (var i = 0; i < 6; i++)
            {
                holidays[i] = new HolidayRequest();
                holidays[i].year = year;
            }

            holidays[0].description = "New Year Day";
            holidays[0].calenderDate = new DateTime(year, 1, 1); // New Year's Day
            holidays[1].description = "Memorial Day";
            holidays[1].calenderDate = new DateTime(year, 5, 31).AddDays(-((int)new DateTime(year, 5, 31).DayOfWeek + 1) % 7); // Memorial Day
            holidays[2].description = "Independence Day";
            holidays[2].calenderDate = new DateTime(year, 7, 4); // Independence Day
            holidays[3].description = "Labor Day";
            holidays[3].calenderDate = GetNthWeekdayOfMonth(year, 9, System.DayOfWeek.Monday, 1); // Labor Day
            holidays[4].description = "Thanksgiving Day";
            holidays[4].calenderDate = GetNthWeekdayOfMonth(year, 11, System.DayOfWeek.Thursday, 4); //Thanksgiving Day
            holidays[5].description = "Christmas Day";
            holidays[5].calenderDate = new DateTime(year, 12, 25); // Christmas Day

            return Create(holidays);
        }

        public static DateTime GetNthWeekdayOfMonth(int year, int month, System.DayOfWeek dayOfWeek, int n)
        {
            DateTime date = new DateTime(year, month, 1);
            int count = 0;
            while (count < n)
            {
                if (date.DayOfWeek == dayOfWeek)
                {
                    count++;
                    if (count == n)
                    {
                        break;
                    }
                }
                date = date.AddDays(1);
            }
            return date;
        }

    }
}
