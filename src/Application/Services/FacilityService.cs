using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.Facility;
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
    public class FacilityService : IFacilityService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private BaseSpecification<Facility> specification;
        private Expression<Func<Facility, bool>> expression;

        private const string AlreadyExistsStr = "Device already exists";
        private const string DoesNotExistStr = "Device does not exist";


        private int pageSize = 10;
        private int pageNumber = 0;

        public FacilityService(IRepositoryFactory repositoryFactory,
            IMapper mapper)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
        }

        private ISpecification<Facility> GetSpecification(Expression<Func<Facility, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<Facility>(expression);
            //specification.IncludeExp = p => p.Include(o => o.TenantBasicDetail);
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

        public async Task<EntityResponseModel> CreateAsync(IAuditableRequest model)
        {
            Log.Information("Create New Facility {@model}", model);
            FacilityResponse? Response = null;
            Facility details = null;
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            var Request = (FacilityRequest)model;
            specification = new BaseSpecification<Facility>(expression);
            var existingDetails = await _repositoryFactory.GetRepository<Facility>().Find(specification).Where(x => x.Id == Request.id).CountAsync();
            if (existingDetails == 0)
            {
                details = _mapper.Map<FacilityRequest, Facility>(Request);
                await _repositoryFactory.GetRepository<Facility>().AddAsync(details);

                Response = _mapper.Map<Facility, FacilityResponse>(details);
                Log.Information(" Facility Created of {@Response}", Response);
            }
            else
            {
                message = AlreadyExistsStr;
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, message),
                Entity = details,
                EntityResponse = Response
            };
            return entityResponseModel;
        }
        public async Task<EntityResponseModel> GetAsync(FilterCondition? filterCondition = null)
        {
            List<FacilityResponse> Response = new();
            List<Facility> details = new();
            expression = v => v.IsDeleted != true;
            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new Facility(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<Facility>().CountAsync(expression);
            Log.Information(" Facility Count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                details = _repositoryFactory.GetRepository<Facility>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();

                if (details != null)
                {
                    Response = _mapper.Map<List<Facility>, List<FacilityResponse>>(details);
                    Log.Information("List of Facility Response {@Response}", Response);
                }
            }
            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = details,
                EntityResponse = Response
            };
        }
        #region NotImplemented
        public Task<EntityResponseModel> UpdateAsync(IAuditableRequest model)
        {
            throw new NotImplementedException();
        }
        public Task<bool> DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }
        #endregion
    }
}
