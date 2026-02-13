using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.VideoCategory;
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
    public class VideoCategoryService : IVideoCategoryService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITenantService _tenantService;
        private BaseSpecification<VideoCategory> specification;
        private Expression<Func<VideoCategory, bool>> expression;

        private const string AlreadyExistsStr = "Video category already exists";
        private const string DoesNotExistStr = "Video category does not exist";
        private int pageSize = 10;
        private int pageNumber = 0;

        public VideoCategoryService(IRepositoryFactory repositoryFactory,
            IMapper mapper)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;


        }
        private ISpecification<VideoCategory> GetSpecification(Expression<Func<VideoCategory, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<VideoCategory>(expression);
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

        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            List<VideoCategoryResponse> Response = new();
            expression = v => v.IsDeleted != true;
            List<VideoCategory> services = new();

            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new VideoCategory(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<VideoCategory>().CountAsync(expression);
            Log.Information("VideoCategory count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                services = (_repositoryFactory.GetRepository<VideoCategory>().Find(GetSpecification(expression, sortField, sortOrder))).ToList();
                Log.Information("List of services from VideoCategory {@services}", services.FirstOrDefault());

                if (services != null)
                {
                    Response = _mapper.Map<List<VideoCategory>, List<VideoCategoryResponse>>(services);
                    Log.Information("List of Response from VideoCategory {@Response}", Response.FirstOrDefault());
                }
            }

            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = services,
                EntityResponse = Response
            };
        }
        public async Task<EntityResponseModel?> CreateAsync(IAuditableRequest model)
        {
            Log.Information("Create new VideoCategory {@model}", model);
            VideoCategoryResponse? Response = new();
            expression = v => v.IsDeleted != true;
            VideoCategory? services = new();
            specification = new BaseSpecification<VideoCategory>(expression);
            var message = string.Empty;
            var Request = (VideoCategoryRequest)model;
            var existingDetails = await _repositoryFactory.GetRepository<VideoCategory>().Find(specification).Where(x => x.Id == Request.id).CountAsync();
            if (existingDetails == 0)
            {
                services = _mapper.Map<VideoCategoryRequest, VideoCategory>(Request);
                await _repositoryFactory.GetRepository<VideoCategory>().AddAsync(services);

                Response = _mapper.Map<VideoCategory, VideoCategoryResponse>(services);
                Log.Information("VideoCategory created of {@Response}", Response);
            }
            else
            {
                message = AlreadyExistsStr;
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, message),
                Entity = services,
                EntityResponse = Response
            };
            return entityResponseModel;
        }
        #region NotImplemented
        public Task<bool> DeleteAsync(int id)
        {

            throw new NotImplementedException();
            //return true;
        }
        #endregion

        public async Task<EntityResponseModel?> UpdateAsync(IAuditableRequest model)
        {
            Log.Information("Update VideoCategory {@model}", model);
            VideoCategoryResponse? Response = new();
            expression = v => v.IsDeleted != true;
            VideoCategory? services = new();
            specification = new BaseSpecification<VideoCategory>(expression);
            var message = string.Empty;
            VideoCategoryRequest Request = (VideoCategoryRequest)model;

            var existingDetails = _repositoryFactory.GetRepository<VideoCategory>().Find(specification).Where(x => x.Id == Request.id).ToList();

            if (existingDetails.IsNullOrAny())
            {
                services = existingDetails.FirstOrDefault();
                _mapper.Map(Request, services);
                if (await _repositoryFactory.GetRepository<VideoCategory>().UpdateAsync(services))
                {
                    Response = _mapper.Map<VideoCategory, VideoCategoryResponse>(services);
                    Log.Information("Updated VideoCategory Response {@Response}", Response);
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
                Entity = services,
                EntityResponse = Response
            };
        }
    }
}
