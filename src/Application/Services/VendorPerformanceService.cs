using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.VendorPerformance;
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
    public class VendorPerformanceService : IVendorPerforamceService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITenantService _tenantService;
        private BaseSpecification<VendorPerformance> specification;
        private Expression<Func<VendorPerformance, bool>> expression;

        private const string AlreadyExistsStr = "VendorPerformance already exists";
        private const string DoesNotExistStr = "VendorPerformance does not exist";
        private int pageSize = 10;
        private int pageNumber = 0;

        public VendorPerformanceService(IRepositoryFactory repositoryFactory,
            IMapper mapper)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;

        }
        private ISpecification<VendorPerformance> GetSpecification(Expression<Func<VendorPerformance, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<VendorPerformance>(expression);
            specification.IncludeExp = p => p.Include(o => o.vendors);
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
            Log.Information("Update VendorPerformance {@model}", model);
            VendorPerformanceResponse? Response = new();
            expression = v => v.IsDeleted != true;
            VendorPerformance? vendor = new();
            specification = new BaseSpecification<VendorPerformance>(expression);
            var message = string.Empty;
            VendorPerformanceRequest Request = (VendorPerformanceRequest)model;

            var existingDetails = _repositoryFactory.GetRepository<VendorPerformance>().Find(specification).Where(x => x.Id == Request.id).ToList();

            if (existingDetails.IsNullOrAny() && Request.Rating <= 5)
            {
                vendor = existingDetails?.FirstOrDefault();
                vendor.SelectYear = Request.SelectYear;
                vendor.Rating = Request.Rating;
                vendor.Comments = Request.Comments;

                if (await _repositoryFactory.GetRepository<VendorPerformance>().UpdateAsync(vendor))
                {
                    Response = _mapper.Map<VendorPerformance, VendorPerformanceResponse>(vendor);
                    Log.Information("Updated VendorPerformance Response {@Response}", Response);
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
                Entity = vendor,
                EntityResponse = Response
            };
        }

        public async Task<EntityResponseModel?> CreateAsync(IAuditableRequest model)
        {
            Log.Information("Create VendorPerformance {@mode}", model);
            VendorPerformanceResponse? Response = new();
            expression = v => v.IsDeleted != true;
            VendorPerformance? vendor = new();
            specification = new BaseSpecification<VendorPerformance>(expression);
            var message = string.Empty;
            var Request = (VendorPerformanceRequest)model;
            var existingDetails = await _repositoryFactory.GetRepository<VendorPerformance>().Find(specification).Where(x => x.Id == Request.id).CountAsync();
            if (existingDetails == 0)
            {
                vendor = _mapper.Map<VendorPerformanceRequest, VendorPerformance>(Request);
                await _repositoryFactory.GetRepository<VendorPerformance>().AddAsync(vendor);

                Response = _mapper.Map<VendorPerformance, VendorPerformanceResponse>(vendor);
                Log.Information("VendorPerformance created of {@Response}", Response);
            }
            else
            {
                message = AlreadyExistsStr;
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, message),
                Entity = vendor,
                EntityResponse = Response
            };
            return entityResponseModel;
        }

        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            List<VendorPerformanceResponse> Response = new();
            expression = v => v.IsDeleted != true;
            List<VendorPerformance> vendorPerformances = new();

            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new VendorPerformance(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<VendorPerformance>().CountAsync(expression);
            Log.Information("VendorPerformance count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                vendorPerformances = _repositoryFactory.GetRepository<VendorPerformance>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();
                Log.Information("List of vendorPerformances from VendorPerformance {@vendorPerformances}", vendorPerformances.FirstOrDefault());
                if (vendorPerformances != null)
                {
                    Response = _mapper.Map<List<VendorPerformance>, List<VendorPerformanceResponse>>(vendorPerformances);
                    Log.Information("List of  Response from VendorPerformance  {@Response}", Response.FirstOrDefault());
                }
            }
            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = vendorPerformances,
                EntityResponse = Response
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            Log.Information("Delete vendor performance with id {@id}", id);
            VendorPerformanceResponse? Response = new();
            expression = v => v.IsDeleted != true;
            VendorPerformance? vendorPerformance = new();
            specification = new BaseSpecification<VendorPerformance>(expression);
            var message = string.Empty;
            var existingService = _repositoryFactory.GetRepository<VendorPerformance>().Find(specification).Where(x => x.Id == id).ToList();

            if (existingService.IsNullOrAny())
            {
                vendorPerformance = existingService?.FirstOrDefault();
                vendorPerformance.IsDeleted = true;
                await _repositoryFactory.GetRepository<VendorPerformance>().UpdateAsync(vendorPerformance);

                Response = _mapper.Map<VendorPerformance, VendorPerformanceResponse>(vendorPerformance);
                Log.Information("Deleted VendorPerformance Response {@Response}", Response);
            }
            else
            {
                message = DoesNotExistStr;
            }
            return true;
        }
    }
}
