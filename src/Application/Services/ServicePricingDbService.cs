using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.ServicePricingDB;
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
    public class ServicePricingDbService : IServicePricingDbService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private BaseSpecification<ServicePricingDb> specification;
        private Expression<Func<ServicePricingDb, bool>> expression;

        private const string AlreadyExistsStr = "ServicePricingDb already exists";
        private const string DoesNotExistStr = "ServicePricingDb does not exist";
        private int pageSize = 10;
        private int pageNumber = 0;

        public ServicePricingDbService(IRepositoryFactory repositoryFactory,
            IMapper mapper)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
        }

        private ISpecification<ServicePricingDb> GetSpecification(Expression<Func<ServicePricingDb, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<ServicePricingDb>(expression);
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

        public async Task<EntityResponseModel> CreateAsync(IAuditableRequest model)
        {
            Log.Information("Create New  ServicePricing {@model}", model);
            ServicePricingDbResponse? Response = new();
            ServicePricingDb? services = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            var Request = (ServicePricingDbRequest)model;
            specification = new BaseSpecification<ServicePricingDb>(expression);
            var existingDetails = await _repositoryFactory.GetRepository<ServicePricingDb>().Find(specification).Where(x => x.Id == Request.id).CountAsync();
            if (existingDetails == 0)
            {
                services = _mapper.Map<ServicePricingDbRequest, ServicePricingDb>(Request);
                await _repositoryFactory.GetRepository<ServicePricingDb>().AddAsync(services);

                Response = _mapper.Map<ServicePricingDb, ServicePricingDbResponse>(services);
                Log.Information("ServicePricing created of {@Response}", Response);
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


        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            List<ServicePricingDbResponse> Response = new();
            List<ServicePricingDb> details = new();
            expression = v => v.IsDeleted != true;

            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new ServicePricingDb(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<ServicePricingDb>().CountAsync(expression);
            Log.Information("ServicePricing Count {@Count}", count);

            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                details = _repositoryFactory.GetRepository<ServicePricingDb>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();
                Log.Information("List of ServicePricing details{@details}", details.FirstOrDefault());


                if (details != null)
                {
                    Response = _mapper.Map<List<ServicePricingDb>, List<ServicePricingDbResponse>>(details);
                    Log.Information("List of ServicePricing Response {@Response}", Response.FirstOrDefault());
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
            Log.Information("Update ServicePricing {@model}", model);
            ServicePricingDbResponse? Response = new();
            ServicePricingDb? details = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            ServicePricingDbRequest Request = (ServicePricingDbRequest)model;
            specification = new BaseSpecification<ServicePricingDb>(expression);
            var existingDetails = _repositoryFactory.GetRepository<ServicePricingDb>().Find(specification).Where(x => x.Id == Request.id).ToList();

            if (existingDetails.IsNullOrAny())
            {
                details = existingDetails.FirstOrDefault();
                _mapper.Map(Request, details);
                if (await _repositoryFactory.GetRepository<ServicePricingDb>().UpdateAsync(details))
                {
                    Response = _mapper.Map<ServicePricingDb, ServicePricingDbResponse>(details);
                    Log.Information("Updated ServicePricing Response {@Response}", Response);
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

        public async Task<bool> DeleteAsync(int id)
        {
            Log.Information("Delete ServicePricing with id {@id}", id);

            ServicePricingDbResponse Response = null;
            ServicePricingDb details = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            specification = new BaseSpecification<ServicePricingDb>(expression);
            var existingDetails = _repositoryFactory.GetRepository<ServicePricingDb>().Find(specification).Where(x => x.Id == id).ToList();

            if (existingDetails.IsNullOrAny())
            {
                details = existingDetails.FirstOrDefault();
                details.IsDeleted = true;
                await _repositoryFactory.GetRepository<ServicePricingDb>().UpdateAsync(details);

                Response = _mapper.Map<ServicePricingDb, ServicePricingDbResponse>(details);
                Log.Information("Deleted ServicePricing Response {@Response}", Response);
            }
            else
            {
                message = DoesNotExistStr;
            }

            return true;
        }
    }
}

