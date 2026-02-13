using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.ChangeShift;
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
    public class ChangeShiftService : IChangeShiftService
    {
        #region Private Readonly
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private Expression<Func<ChangeShift, bool>> expression;
        private BaseSpecification<ChangeShift> specification;

        #endregion
        #region Consts
        private const string AlreadyExistsStr = "Change Shift already exists";
        private const string DoesNotExistStr = "Change Shift does not exist";

        #region Private Variables
        private int pageSize = 10;
        private int pageNumber = 0;
        #endregion

        public ChangeShiftService(IRepositoryFactory repositoryFactory,
            IMapper mapper)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
        }

        private ISpecification<ChangeShift> GetSpecification(Expression<Func<ChangeShift, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<ChangeShift>(expression);
            //specification.IncludeExp = p => p.Include(o => o.EmployeeRoles);
            specification.IncludeExp = s => s.Include(c => c.Shift);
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
            Log.Information("Create New ChangeShift {@model}", model);
            ChangeShiftResponse? changeShiftResponse = null;
            ChangeShift? changeShift = null;
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            ChangeShiftRequest changeShiftRequest = (ChangeShiftRequest)model;
            specification = new BaseSpecification<ChangeShift>(expression);
            var existingDetail = await _repositoryFactory.GetRepository<ChangeShift>().Find(specification).Where(x => x.Id == changeShiftRequest.id).CountAsync();

            if (existingDetail == 0)
            {
                changeShift = _mapper.Map<ChangeShiftRequest, ChangeShift>(changeShiftRequest);
                await _repositoryFactory.GetRepository<ChangeShift>().AddAsync(changeShift);

                changeShiftResponse = _mapper.Map<ChangeShift, ChangeShiftResponse>(changeShift);
                Log.Information("Created New ChangeShift responses {@model}", model);
            }
            else
            {
                message = AlreadyExistsStr;
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(changeShiftResponse, message),
                Entity = changeShift,
                EntityResponse = changeShiftResponse
            };
            return entityResponseModel;
        }

        public Task<bool> DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            List<ChangeShiftResponse> changeShiftResponses = new();
            List<ChangeShift> changeShifts = new();
            expression = v => v.IsDeleted != true;

            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;
                expression = expression.GetExpressionFromProperties(new ChangeShift(), filterCondition);

            }
            int count = await _repositoryFactory.GetRepository<ChangeShift>().CountAsync(expression);
            Log.Information("Get the ChangeShift Count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize == 0 ? 1 : count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                changeShifts = _repositoryFactory.GetRepository<ChangeShift>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();

                if (changeShifts.IsNullOrAny())
                {
                    changeShiftResponses = _mapper.Map<List<ChangeShift>, List<ChangeShiftResponse>>(changeShifts);
                    Log.Information("getting ChangeShift Responses {@changeShiftResponses}", changeShiftResponses);
                }
            }

            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(changeShiftResponses, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = changeShifts,
                EntityResponse = changeShiftResponses
            };
        }

        public async Task<EntityResponseModel?> UpdateAsync(IAuditableRequest model)
        {
            Log.Information("Update current ChangeShift{@model}", model);
            ChangeShiftResponse changeShiftResponse = new();
            ChangeShift changeShift = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            ChangeShiftRequest changeShiftRequest = (ChangeShiftRequest)model;
            specification = new BaseSpecification<ChangeShift>(expression);
            var existingDetail = _repositoryFactory.GetRepository<ChangeShift>().Find(specification).Where(x => x.Id == changeShiftRequest.id).ToList();

            if (existingDetail.IsNullOrAny())
            {
                changeShift = existingDetail.FirstOrDefault();
                _mapper.Map(changeShiftRequest, changeShift);
                if (await _repositoryFactory.GetRepository<ChangeShift>().UpdateAsync(changeShift))
                {
                    changeShiftResponse = _mapper.Map<ChangeShift, ChangeShiftResponse>(changeShift);
                    Log.Information("Check the Response which has been Updated from current ChangeShift {@Response}", changeShiftResponse);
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
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(changeShiftResponse, message),
                Entity = changeShift,
                EntityResponse = changeShiftResponse
            };
            #endregion
        }
    }
}
