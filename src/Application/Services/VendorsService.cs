using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.Vendors;
using Naava.Application.Helpers;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.Core.Entities;
using Naava.Infrastructure.Repository.Interfaces;
using Naava.Infrastructure.Specifications;
using Naava.Infrastructure.Specifications.Interfaces;
using Newtonsoft.Json;
using Serilog;
using System.Linq.Expressions;

namespace Naava.Application.Services
{
    public class VendorsService : IVendorsService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private BaseSpecification<Vendors> specification;
        private Expression<Func<Vendors, bool>> expression;

        private const string AlreadyExistsStr = "Vendors already exists";
        private const string DoesNotExistStr = "Vendors does not exist";
        private int pageSize = 10;
        private int pageNumber = 0;

        public VendorsService(IRepositoryFactory repositoryFactory,
            IMapper mapper)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;


        }

        private ISpecification<Vendors> GetSpecification(Expression<Func<Vendors, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<Vendors>(expression);
            specification.IncludeExp = p => p.Include(x => x.Address);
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
            Log.Information("Create new Vendors {@model}", model);
            VendorsResponse? Response = new();
            expression = v => v.IsDeleted != true;
            Vendors? services = new();
            specification = new BaseSpecification<Vendors>(expression);
            var message = string.Empty;
            var Request = (VendorsRequest)model;

            var existingDetails = await _repositoryFactory.GetRepository<Vendors>().Find(specification).Where(x => x.Id == Request.id).CountAsync();
            if (existingDetails == 0)
            {
                services = _mapper.Map<VendorsRequest, Vendors>(Request);
                await _repositoryFactory.GetRepository<Vendors>().AddAsync(services);
                Response = _mapper.Map<Vendors, VendorsResponse>(services);
                Log.Information(" Vendors created of {@Response}", Response);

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
            List<VendorsResponse> Response = new();
            expression = v => v.IsDeleted != true;
            List<Vendors> details = new();

            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new Vendors(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<Vendors>().CountAsync(expression);
            Log.Information("Vendors count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                details = _repositoryFactory.GetRepository<Vendors>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();
                Log.Information("List of details from QuestionnairePattern {@details}", details.FirstOrDefault());
                if (details != null)
                {
                    Response = _mapper.Map<List<Vendors>, List<VendorsResponse>>(details);
                    Log.Information("List of Response from QuestionnairePattern {@Response}", Response.FirstOrDefault());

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
            Log.Information("Update Vendors {@model}", model);
            VendorsResponse? Response = new();
            expression = v => v.IsDeleted != true;
            Vendors? details = new();
            specification = new BaseSpecification<Vendors>(expression);
            var message = string.Empty;
            VendorsRequest Request = (VendorsRequest)model;
            var existingDetails = _repositoryFactory.GetRepository<Vendors>().Find(specification).Where(x => x.Id == Request.id).ToList();

            if (existingDetails.IsNullOrAny())
            {
                details = existingDetails.FirstOrDefault();
                _mapper.Map(Request, details);
                if (await _repositoryFactory.GetRepository<Vendors>().UpdateAsync(details))
                {
                    Response = _mapper.Map<Vendors, VendorsResponse>(details);
                    Log.Information("Updated Vendors Response {@Response}", Response);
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
        public class VendorsRequestMappingProfile : Profile
        {
            public VendorsRequestMappingProfile()
            {
                CreateMap<VendorsRequest, Vendors>()
                    .ForMember(dest => dest.Services, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.Services)))
                    .ForMember(dest => dest.ProductList, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.ProductList)));
            }
        }
        public class VendorsResponseMappingProfile : Profile
        {
            public VendorsResponseMappingProfile()
            {
                CreateMap<Vendors, VendorsResponse>()
                    .ForMember(dest => dest.Services, opt => opt.MapFrom(src => JsonConvert.DeserializeObject(src.Services)))
                    .ForMember(dest => dest.ProductList, opt => opt.MapFrom(src => JsonConvert.DeserializeObject(src.ProductList)));
            }
        }
        public async Task<bool> DeleteAsync(int id)
        {
            Log.Information("Delete Vendors with id {@id}", id);

            VendorsResponse Response = null;
            expression = v => v.IsDeleted != true;
            Vendors details = new();
            specification = new BaseSpecification<Vendors>(expression);
            var message = string.Empty;

            var existingDetails = _repositoryFactory.GetRepository<Vendors>().Find(specification).Where(x => x.Id == id).ToList();

            if (existingDetails.IsNullOrAny())
            {
                details = existingDetails.FirstOrDefault();
                details.IsDeleted = true;
                await _repositoryFactory.GetRepository<Vendors>().UpdateAsync(details);

                Response = _mapper.Map<Vendors, VendorsResponse>(details);
                Log.Information("Deleted Vendors Response {@Response}", Response);

            }
            else
            {
                message = DoesNotExistStr;
            }
            return true;
        }
    }
}
