using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.ShopProduct;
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
    public class ShopProductService : IShopProductService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private BaseSpecification<ShopProduct> specification;
        private Expression<Func<ShopProduct, bool>> expression;

        private const string AlreadyExistsStr = "Product already exists";
        private const string DoesNotExistStr = "Product does not exist";
        private int pageSize = 10;
        private int pageNumber = 0;

        public ShopProductService(IRepositoryFactory repositoryFactory,
            IMapper mapper)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
        }

        private ISpecification<ShopProduct> GetSpecification(Expression<Func<ShopProduct, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<ShopProduct>(expression);
            //specification.IncludeExp = p => p.Include(o => o.EmployeeRoles);
            if (sortField != "none" && !string.IsNullOrEmpty(sortField))
                specification.OrderByDescending = p => p.GetSortOrder(sortField, sortOrder);
            else
                specification.OrderByDescending = p => p.OrderByDescending(p => p.IsDeleted)
                                                   .ThenByDescending(p => p.CreatedDate)
                                                   .ThenByDescending(p => p.Id);
            specification.IsPagingEnabled = true;
            specification.Skip = pageNumber * pageSize;
            specification.Take = pageSize;

            return specification;
        }

        public async Task<EntityResponseModel?> CreateAsync(IAuditableRequest model)
        {
            Log.Information("Create new ShopProduct {@model}", model);
            ShopProductResponse? Response = new();
            ShopProduct? services = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            var Request = (ShopProductRequest)model;
            specification = new BaseSpecification<ShopProduct>(expression);
            var existingDetails = await _repositoryFactory.GetRepository<ShopProduct>().Find(specification).Where(x => x.Id == Request.id).CountAsync();
            if (existingDetails == 0)
            {
                services = _mapper.Map<ShopProductRequest, ShopProduct>(Request);
                await _repositoryFactory.GetRepository<ShopProduct>().AddAsync(services);

                Response = _mapper.Map<ShopProduct, ShopProductResponse>(services);
                Log.Information("ShopProduct created of {@Response}", Response);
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

        public Task<bool> DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            List<ShopProductResponse> Response = new();
            List<ShopProduct> details = new();
            expression = v => v.IsDeleted != true;
            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new ShopProduct(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<ShopProduct>().CountAsync(expression);
            Log.Information("ShopProduct count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                details = _repositoryFactory.GetRepository<ShopProduct>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();
                Log.Information("List of details from ShopProduct {@details}", details.FirstOrDefault());
                if (details != null)
                {
                    Response = _mapper.Map<List<ShopProduct>, List<ShopProductResponse>>(details);
                    Log.Information("List of response from ShopProduct  {@Response}", Response.FirstOrDefault());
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
            Log.Information("Update ShopProduct {@model}", model);
            ShopProductResponse? Response = new();
            ShopProduct? details = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            ShopProductRequest Request = (ShopProductRequest)model;
            specification = new BaseSpecification<ShopProduct>(expression);
            var existingDetails = _repositoryFactory.GetRepository<ShopProduct>().Find(specification).Where(x => x.Id == Request.id).ToList();

            if (existingDetails.IsNullOrAny())
            {
                details = existingDetails.FirstOrDefault();
                _mapper.Map(Request, details);
                if (await _repositoryFactory.GetRepository<ShopProduct>().UpdateAsync(details))
                {
                    Response = _mapper.Map<ShopProduct, ShopProductResponse>(details);
                    Log.Information("Updated ShopProduct Response {@Response}", Response);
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
