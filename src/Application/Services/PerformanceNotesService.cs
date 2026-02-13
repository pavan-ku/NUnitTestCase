using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.PerformanceNotes;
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
    public class PerformanceNotesService : IPerformanceNotesService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private BaseSpecification<PerformanceNotes> specification;
        private Expression<Func<PerformanceNotes, bool>> expression;

        private const string AlreadyExistsStr = "Note already exists";
        private const string DoesNotExistStr = "Note does not exist";

        private int pageSize = 10;
        private int pageNumber = 0;
        public PerformanceNotesService(IRepositoryFactory repositoryFactory,
             IMapper mapper, IHttpContextAccessor httpContextAccessor)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;

            _httpContextAccessor = httpContextAccessor;

        }

        private ISpecification<PerformanceNotes> GetSpecification(Expression<Func<PerformanceNotes, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<PerformanceNotes>(expression);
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
            Log.Information("Create Performance Notes {@model}", model);
            PerformanceNotesResponse? Response = new();
            expression = v => v.IsDeleted != true;
            PerformanceNotes? note = new();
            specification = new BaseSpecification<PerformanceNotes>(expression);
            var message = string.Empty;
            var Request = (PerformanceNotesRequest)model;
            var existingDetails = await _repositoryFactory.GetRepository<PerformanceNotes>().Find(specification).Where(x => x.Id == Request.id).CountAsync();
            if (existingDetails == 0)
            {
                note = _mapper.Map<PerformanceNotesRequest, PerformanceNotes>(Request);
                await _repositoryFactory.GetRepository<PerformanceNotes>().AddAsync(note);

                Response = _mapper.Map<PerformanceNotes, PerformanceNotesResponse>(note);
                Log.Information("Created Performance Notes of {@Response}", Response);
            }
            else
            {
                message = AlreadyExistsStr;
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, message),
                Entity = note,
                EntityResponse = Response
            };
            return entityResponseModel;
        }
        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            List<PerformanceNotesResponse> Response = new();
            expression = v => v.IsDeleted != true;
            List<PerformanceNotes> notes = new();

            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new PerformanceNotes(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<PerformanceNotes>().CountAsync(expression);
            Log.Information("Performance Notes Count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                notes = _repositoryFactory.GetRepository<PerformanceNotes>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();

                if (notes != null)
                {
                    Response = _mapper.Map<List<PerformanceNotes>, List<PerformanceNotesResponse>>(notes);
                    Log.Information("List of PerformanceNotes Response  {@Response}", Response);
                }
            }
            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = notes,
                EntityResponse = Response
            };
        }
        #region NotImlemented
        public Task<bool> DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }


        public Task<EntityResponseModel> UpdateAsync(IAuditableRequest model)
        {
            throw new NotImplementedException();
        }
        #endregion
    }
}
