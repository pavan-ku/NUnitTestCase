using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.TenantBasicDetails;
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
    public class TenantBasicDetailService : ITenantBasicDetailService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private BaseSpecification<TenantBasicDetail> specification;
        private Expression<Func<TenantBasicDetail, bool>> expression;
        private const string AlreadyExistsStr = "Tenant details already exists";
        private const string DoesNotExistStr = "Tenant details does not exist";
        private int pageSize = 10;
        private int pageNumber = 0;

        public TenantBasicDetailService(IRepositoryFactory repositoryFactory,
            IMapper mapper)
        {
            _mapper = mapper;
            _repositoryFactory = repositoryFactory;
        }

        private ISpecification<TenantBasicDetail> GetSpecification(Expression<Func<TenantBasicDetail, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<TenantBasicDetail>(expression);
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
            Log.Information("Create new TenantBasicDetail {@model}", model);
            TenantBasicDetailsResponse? Response = new();
            TenantBasicDetail? details = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            var Request = (TenantBasicDetailsRequest)model;
            specification = new BaseSpecification<TenantBasicDetail>(expression);
            var existingDetails = await _repositoryFactory.GetRepository<TenantBasicDetail>().Find(specification).Where(x => x.Id == Request.id).CountAsync();
            if (existingDetails == 0)
            {
                details = _mapper.Map<TenantBasicDetailsRequest, TenantBasicDetail>(Request);
                await _repositoryFactory.GetRepository<TenantBasicDetail>().AddAsync(details);

                Response = _mapper.Map<TenantBasicDetail, TenantBasicDetailsResponse>(details);
                Log.Information("TenantBasicDetail created of  {@Response}", Response);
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
        #region NotImplemented
        public Task<bool> DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }
        #endregion

        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            List<TenantBasicDetailsResponse> Response = new();
            List<TenantBasicDetail> details = new();
            expression = v => v.IsDeleted != true;
            var sortField = "none";
            var sortOrder = 1;
            //var config = new MapperConfiguration(cfg =>
            //{
            //    cfg.AddProfile<TenatBasicDetailRequestMappingProfile>();
            //});

            //var mapper = config.CreateMapper();
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new TenantBasicDetail(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<TenantBasicDetail>().CountAsync(expression);
            Log.Information("TenantBasicDetail count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                details = _repositoryFactory.GetRepository<TenantBasicDetail>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();
                Log.Information("List of TenantBasicDetail details {@details}", details.FirstOrDefault());

                if (details != null)
                {
                    Response = _mapper.Map<List<TenantBasicDetailsResponse>>(details);
                    Log.Information("List of TenantBasicDetail response {@Response}", Response.FirstOrDefault());
                }
            }
            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = details,
                EntityResponse = Response
            };
        }

        public async Task<EntityResponseModel?> UpdateAsync(IAuditableRequest model)
        {
            Log.Information("Update TenantBasicDetail {@model}", model);
            TenantBasicDetailsResponse? Response = new();
            TenantBasicDetail? details = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            TenantBasicDetailsRequest Request = (TenantBasicDetailsRequest)model;
            specification = new BaseSpecification<TenantBasicDetail>(expression);
            var existingDetail = _repositoryFactory.GetRepository<TenantBasicDetail>().Find(specification).Where(x => x.Id == Request.id).ToList();

            if (existingDetail.IsNullOrAny())
            {
                details = existingDetail?.FirstOrDefault();
                _mapper.Map(Request, details);
                if (await _repositoryFactory.GetRepository<TenantBasicDetail>().UpdateAsync(details))
                {
                    Response = _mapper.Map<TenantBasicDetail, TenantBasicDetailsResponse>(details);
                    Log.Information("Updated TenantBasicDetail Response {@Response}", Response);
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
                Entity = details,
                EntityResponse = Response
            };
        }

    }
}