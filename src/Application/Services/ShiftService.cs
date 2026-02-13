using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.Shift;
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
    public class ShiftService : IShiftService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private BaseSpecification<Shift> specification;
        private Expression<Func<Shift, bool>> expression;

        private const string AlreadyExistsStr = "Shift already exists";
        private const string DoesNotExistStr = "Shift does not exist";
        private int pageSize = 10;
        private int pageNumber = 0;

        public ShiftService(IRepositoryFactory repositoryFactory,
             IMapper mapper)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
        }

        private ISpecification<Shift> GetSpecification(Expression<Func<Shift, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<Shift>(expression);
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
            Log.Information("Create new Shift {@model}", model);
            ShiftResponse? Response = new();
            Shift? shift = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            var Request = (ShiftRequest)model;
            specification = new BaseSpecification<Shift>(expression);
            var existingshift = await _repositoryFactory.GetRepository<Shift>().Find(specification).Where(x => x.Id == Request.id).CountAsync();
            if (existingshift == 0)
            {
                shift = _mapper.Map<ShiftRequest, Shift>(Request);
                await _repositoryFactory.GetRepository<Shift>().AddAsync(shift);

                Response = _mapper.Map<Shift, ShiftResponse>(shift);
                Log.Information("Shift created of {@Response}", Response);
            }
            else
            {
                message = AlreadyExistsStr;
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, message),
                Entity = shift,
                EntityResponse = Response
            };
            return entityResponseModel;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            Log.Information("Delete current Shift with id {@id}", id);
            ShiftResponse? Response = new();
            Shift? shift = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            specification = new BaseSpecification<Shift>(expression);
            var existingshift = _repositoryFactory.GetRepository<Shift>().Find(specification).Where(x => x.Id == id).ToList();

            if (existingshift.IsNullOrAny())
            {
                shift = existingshift?.FirstOrDefault();
                shift.IsDeleted = true;
                await _repositoryFactory.GetRepository<Shift>().UpdateAsync(shift);

                Response = _mapper.Map<Shift, ShiftResponse>(shift);
                Log.Information("Deleted Shift Response {@Response}", Response);
            }
            else
            {
                message = DoesNotExistStr;
            }
            return true;
        }

        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            List<ShiftResponse> Response = new();
            List<Shift> shifts = new();
            expression = v => v.IsDeleted != true;
            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new Shift(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<Shift>().CountAsync(expression);
            Log.Information("Shift count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                shifts = _repositoryFactory.GetRepository<Shift>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();
                Log.Information("List of shifts from Shift {@shifts}", shifts.FirstOrDefault());
                if (shifts != null)
                {
                    Response = _mapper.Map<List<Shift>, List<ShiftResponse>>(shifts);
                    Log.Information("List of Shift response {@Response}", Response.FirstOrDefault());
                }
            }
            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = shifts,
                EntityResponse = Response
            };
        }

        public async Task<EntityResponseModel?> UpdateAsync(IAuditableRequest model)
        {
            Log.Information("Update current Shift {@model}", model);
            ShiftResponse? Response = new();
            Shift? shift = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            ShiftRequest Request = (ShiftRequest)model;
            specification = new BaseSpecification<Shift>(expression);
            var existingshift = _repositoryFactory.GetRepository<Shift>().Find(specification).Where(x => x.Id == Request.id).ToList();
            if (existingshift.IsNullOrAny())
            {
                shift = existingshift?.FirstOrDefault();
                shift.ShiftLabel = (Request.shiftLabel);
                shift.ArrivalTime = (Request.arrivalTime);
                shift.ExitTime = (Request.exitTime);
                shift.LunchBreakStartTime = (Request.lunchBreakStartTime);
                shift.LunchBreakEndTime = (Request.lunchBreakEndTime);
                if (await _repositoryFactory.GetRepository<Shift>().UpdateAsync(shift))
                {
                    Response = _mapper.Map<Shift, ShiftResponse>(shift);
                    Log.Information("Shift Response updated {@Response}", Response);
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
                Entity = shift,
                EntityResponse = Response
            };
        }
    }
}
