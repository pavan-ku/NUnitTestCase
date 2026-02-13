using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.HiringInitiatives;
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
    public class HiringInitiativesService : IHiringInitiativesService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private BaseSpecification<HiringInitiatives> specification;
        private Expression<Func<HiringInitiatives, bool>> expression;

        private const string AlreadyExistsStr = "Hiring Initiatives already exists";
        private const string DoesNotExistStr = "Hiring Initiatives does not exist";

        private int pageSize = 10;
        private int pageNumber = 0;
        public HiringInitiativesService(IRepositoryFactory repositoryFactory,
             IMapper mapper)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
        }

        private ISpecification<HiringInitiatives> GetSpecification(Expression<Func<HiringInitiatives, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<HiringInitiatives>(expression);
            specification.IncludeExp = p => p.Include(x => x.Job);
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
            Log.Information("Create new HiringInitiatives {@model}", model);
            HiringInitiativesResponse? Response = null;
            HiringInitiatives hiring = null;
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            var Request = (HiringInitiativesRequest)model;
            specification = new BaseSpecification<HiringInitiatives>(expression);
            var existinghiring = await _repositoryFactory.GetRepository<HiringInitiatives>().Find(specification).Where(x => x.Id == Request.id).CountAsync();
            if (existinghiring == 0)
            {
                hiring = _mapper.Map<HiringInitiativesRequest, HiringInitiatives>(Request);
                await _repositoryFactory.GetRepository<HiringInitiatives>().AddAsync(hiring);

                Response = _mapper.Map<HiringInitiatives, HiringInitiativesResponse>(hiring);
                Log.Information(" Created HiringInitiatives of {@Response}", Response);
            }
            else
            {
                message = AlreadyExistsStr;
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, message),
                Entity = hiring,
                EntityResponse = Response
            };
            return entityResponseModel;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            Log.Information("Delete current HiringDetails with id {@id}", id);
            HiringInitiativesResponse Response = null;
            HiringInitiatives hiring = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            specification = new BaseSpecification<HiringInitiatives>(expression);
            var existingHiring = _repositoryFactory.GetRepository<HiringInitiatives>().Find(specification).Where(x => x.Id == id).ToList();

            if (existingHiring.IsNullOrAny())
            {
                hiring = existingHiring.FirstOrDefault();
                hiring.IsDeleted = true;
                await _repositoryFactory.GetRepository<HiringInitiatives>().UpdateAsync(hiring);

                Response = _mapper.Map<HiringInitiatives, HiringInitiativesResponse>(hiring);
                Log.Information(" Deleted HiringDetails Response {@Response}", Response);
            }
            else
            {
                message = DoesNotExistStr;
            }
            return true;
        }

        public async Task<EntityResponseModel> GetAsync(FilterCondition? filterCondition = null)
        {
            List<HiringInitiativesResponse> Response = new();
            List<HiringInitiatives> hiring = new();
            expression = v => v.IsDeleted != true;
            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new HiringInitiatives(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<HiringInitiatives>().CountAsync(expression);
            Log.Information("HiringInitiatives Count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                hiring = _repositoryFactory.GetRepository<HiringInitiatives>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();

                if (hiring != null)
                {
                    Response = _mapper.Map<List<HiringInitiatives>, List<HiringInitiativesResponse>>(hiring);
                    Log.Information("List of HiringInitiatives Response {@Response}", Response);
                }
            }
            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = hiring,
                EntityResponse = Response
            };
        }

        public async Task<EntityResponseModel> UpdateAsync(IAuditableRequest model)
        {
            Log.Information("Update current HiringInitiatives {@model}", model);
            HiringInitiativesResponse Response = null;
            HiringInitiatives hiring = null;
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            HiringInitiativesRequest Request = (HiringInitiativesRequest)model;
            specification = new BaseSpecification<HiringInitiatives>(expression);
            var existinghiring = _repositoryFactory.GetRepository<HiringInitiatives>().Find(specification).Where(x => x.Id == Request.id).ToList();
            if (existinghiring.IsNullOrAny())
            {
                hiring = existinghiring.FirstOrDefault();

                hiring.Job = null;
                _mapper.Map(Request, hiring);
                if (await _repositoryFactory.GetRepository<HiringInitiatives>().UpdateAsync(hiring))
                {
                    Response = _mapper.Map<HiringInitiatives, HiringInitiativesResponse>(hiring);
                    Log.Information(" Updated HiringInitiatives Response {@Response}", Response);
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
                Entity = hiring,
                EntityResponse = Response
            };
        }
    }
}
