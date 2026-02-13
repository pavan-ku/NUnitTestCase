using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.PerformanceReview;
using Naava.Application.Helpers;
using Naava.Application.Interfaces;
using Naava.Application.Mappers;
using Naava.Common;
using Naava.Core.Entities;
using Naava.Infrastructure.Repository.Interfaces;
using Naava.Infrastructure.Specifications;
using Naava.Infrastructure.Specifications.Interfaces;
using Serilog;
using System.Linq.Expressions;

namespace Naava.Application.Services
{
    public class PerformanceReviewService : IPerformanceReviewService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private BaseSpecification<PerformanceReview> specification;
        private Expression<Func<PerformanceReview, bool>> expression;

        private const string AlreadyExistsStr = "Perfromance Grade must be less than or equal to 5";
        private const string DoesNotExistStr = "Review does not exist";

        private int pageSize = 10;
        private int pageNumber = 0;

        public PerformanceReviewService(IRepositoryFactory repositoryFactory,
             IMapper mapper, IHttpContextAccessor httpContextAccessor)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;

            _httpContextAccessor = httpContextAccessor;

        }

        private ISpecification<PerformanceReview> GetSpecification(Expression<Func<PerformanceReview, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<PerformanceReview>(expression);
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
            Log.Information("Create new Job {@model}", model);
            PerformanceReviewResponse? Response = new();
            expression = v => v.IsDeleted != true;
            PerformanceReview? Review = new();
            specification = new BaseSpecification<PerformanceReview>(expression);
            var message = string.Empty;
            var Request = (PerformanceReviewRequest)model;
            var config = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<PerformanceReviewRequestMapper>();
            });

            var mapper = config.CreateMapper();
            var existingDetails = await _repositoryFactory.GetRepository<PerformanceReview>().Find(specification).Where(x => x.Id == Request.id).CountAsync();
            if (existingDetails == 0 && Request.performanceGrade <= 5)
            {
                Review = _mapper.Map<PerformanceReviewRequest, PerformanceReview>(Request);
                await _repositoryFactory.GetRepository<PerformanceReview>().AddAsync(Review);

                Response = _mapper.Map<PerformanceReview, PerformanceReviewResponse>(Review);
                Log.Information(" Created Performance Review of {@Response}", Response);
            }
            else
            {
                message = AlreadyExistsStr;
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, message),
                Entity = Review,
                EntityResponse = Response
            };
            return entityResponseModel;
        }
        #region NotImpltemented
        public Task<bool> DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }
        public Task<EntityResponseModel> UpdateAsync(IAuditableRequest model)
        {
            throw new NotImplementedException();
        }
        #endregion
        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            List<PerformanceReviewResponse> Response = new();
            expression = v => v.IsDeleted != true;
            List<PerformanceReview> reviews = new();

            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new PerformanceReview(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<PerformanceReview>().CountAsync(expression);
            Log.Information(" Performance Review Count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                reviews = _repositoryFactory.GetRepository<PerformanceReview>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();

                if (reviews != null)
                {
                    Response = _mapper.Map<List<PerformanceReview>, List<PerformanceReviewResponse>>(reviews);
                    Log.Information("Performance Review Created of {@Response}", Response);
                }
            }
            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = reviews,
                EntityResponse = Response
            };
        }
    }
}
