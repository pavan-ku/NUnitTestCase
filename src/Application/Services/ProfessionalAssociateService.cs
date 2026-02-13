using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.ProfessionalAssociates;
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
    public class ProfessionalAssociateService : IProfessionalAssociateService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private Expression<Func<ProfessionalAssociates, bool>> expression;
        private BaseSpecification<ProfessionalAssociates> specification;

        private const string AlreadyExistsStr = "ProfessionalAssociates already exists";
        private const string DoesNotExistStr = "ProfessionalAssociates does not exist";

        private int pageSize = 10;
        private int pageNumber = 0;

        public ProfessionalAssociateService(IRepositoryFactory repositoryFactory,
            IMapper mapper, IHttpContextAccessor httpContextAccessor)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;

            _httpContextAccessor = httpContextAccessor;

        }

        private ISpecification<ProfessionalAssociates> GetSpecification(Expression<Func<ProfessionalAssociates, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<ProfessionalAssociates>(expression);
            specification.IncludeExp = p => p.Include(o => o.BusinessAddress);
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
            Log.Information("Create New Professional Associate {@model}", model);
            ProfessionalAssociateResponse? Response = new();
            expression = v => v.IsDeleted != true;
            ProfessionalAssociates? services = new();
            specification = new BaseSpecification<ProfessionalAssociates>(expression);
            var message = string.Empty;
            var Request = (ProfessionalAssociateRequest)model;

            var existingDetails = await _repositoryFactory.GetRepository<ProfessionalAssociates>().Find(specification).Where(x => x.Id == Request.id).CountAsync();
            if (existingDetails == 0)
            {
                services = _mapper.Map<ProfessionalAssociateRequest, ProfessionalAssociates>(Request);
                await _repositoryFactory.GetRepository<ProfessionalAssociates>().AddAsync(services);

                Response = _mapper.Map<ProfessionalAssociates, ProfessionalAssociateResponse>(services);
                Log.Information(" Created Professional Associates of {@Response}", Response);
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
            List<ProfessionalAssociateResponse> Response = new();
            expression = v => v.IsDeleted != true;
            List<ProfessionalAssociates> details = new();


            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new ProfessionalAssociates(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<ProfessionalAssociates>().CountAsync(expression);
            Log.Information(" Professional Associates Count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                details = _repositoryFactory.GetRepository<ProfessionalAssociates>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();

                if (details != null)
                {
                    Response = _mapper.Map<List<ProfessionalAssociates>, List<ProfessionalAssociateResponse>>(details);
                    Log.Information("List of Professional Associates Response {@Response}", Response.FirstOrDefault());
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
            Log.Information("Update Professional Associate {@model}", model);
            ProfessionalAssociateResponse? Response = new();
            expression = v => v.IsDeleted != true;
            ProfessionalAssociates? details = new();
            specification = new BaseSpecification<ProfessionalAssociates>(expression);
            var message = string.Empty;
            ProfessionalAssociateRequest Request = (ProfessionalAssociateRequest)model;
            var existingDetails = _repositoryFactory.GetRepository<ProfessionalAssociates>().Find(specification).Where(x => x.Id == Request.id).ToList();

            if (existingDetails.IsNullOrAny())
            {
                details = existingDetails.FirstOrDefault();
                _mapper.Map(Request, details);
                if (await _repositoryFactory.GetRepository<ProfessionalAssociates>().UpdateAsync(details))
                {
                    Response = _mapper.Map<ProfessionalAssociates, ProfessionalAssociateResponse>(details);
                    Log.Information(" Updated ProfessionalAssociate Response {@Response}", Response);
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
            Log.Information("Delete ProfessionalAssociate with id {@id}", id);

            ProfessionalAssociateResponse Response = null;
            expression = v => v.IsDeleted != true;
            ProfessionalAssociates details = new();
            specification = new BaseSpecification<ProfessionalAssociates>(expression);
            var message = string.Empty;
            var existingDetails = _repositoryFactory.GetRepository<ProfessionalAssociates>().Find(specification).Where(x => x.Id == id).ToList();

            if (existingDetails.IsNullOrAny())
            {
                details = existingDetails.FirstOrDefault();
                details.IsDeleted = true;
                await _repositoryFactory.GetRepository<ProfessionalAssociates>().UpdateAsync(details);

                Response = _mapper.Map<ProfessionalAssociates, ProfessionalAssociateResponse>(details);
                Log.Information("Deleted ProfessionalAssociate Response {@Response}", Response);

            }
            else
            {
                message = DoesNotExistStr;
            }

            return true;
        }
    }
}
