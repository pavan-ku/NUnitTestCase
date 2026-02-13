using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.NonRegisteredDietitian;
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
    public class NonRegisteredDietitianService : INonRegisteredDeititanService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private BaseSpecification<NonRegisteredDietitian> specification;
        private Expression<Func<NonRegisteredDietitian, bool>> expression;

        private const string AlreadyExistsStr = "Dietitian already exists";
        private const string DoesNotExistStr = "Diatitian does not exist";

        private int pageSize = 10;
        private int pageNumber = 0;

        public NonRegisteredDietitianService(IRepositoryFactory repositoryFactory,
             IMapper mapper, IHttpContextAccessor httpContextAccessor)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;

            _httpContextAccessor = httpContextAccessor;

        }

        private ISpecification<NonRegisteredDietitian> GetSpecification(Expression<Func<NonRegisteredDietitian, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<NonRegisteredDietitian>(expression);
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
            Log.Information("Create new Dietitian {@model}", model);
            NonRegisteredDietitianResponse? Response = new();
            expression = v => v.IsDeleted != true;
            NonRegisteredDietitian? dietitian = new();
            specification = new BaseSpecification<NonRegisteredDietitian>(expression);
            var message = string.Empty;
            var Request = (NonRegisteredDietitianRequest)model;
            var existingdietitian = await _repositoryFactory.GetRepository<NonRegisteredDietitian>().Find(specification).Where(x => x.Id == Request.id).CountAsync();
            if (existingdietitian == 0)
            {
                dietitian = _mapper.Map<NonRegisteredDietitianRequest, NonRegisteredDietitian>(Request);
                await _repositoryFactory.GetRepository<NonRegisteredDietitian>().AddAsync(dietitian);

                Response = _mapper.Map<NonRegisteredDietitian, NonRegisteredDietitianResponse>(dietitian);
                Log.Information("Created Dietitian of {@Response}", Response);
            }
            else
            {
                message = AlreadyExistsStr;
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, message),
                Entity = dietitian,
                EntityResponse = Response
            };
            return entityResponseModel;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            Log.Information("Delete current Deititian with id {@id}", id);
            NonRegisteredDietitianResponse? Response = new();
            expression = v => v.IsDeleted != true;
            NonRegisteredDietitian? dietitian = new();
            specification = new BaseSpecification<NonRegisteredDietitian>(expression);
            var message = string.Empty;
            var existingdietitian = _repositoryFactory.GetRepository<NonRegisteredDietitian>().Find(specification).Where(x => x.Id == id).ToList();

            if (existingdietitian.IsNullOrAny())
            {
                dietitian = existingdietitian?.FirstOrDefault();
                dietitian.IsDeleted = true;
                await _repositoryFactory.GetRepository<NonRegisteredDietitian>().UpdateAsync(dietitian);

                Response = _mapper.Map<NonRegisteredDietitian, NonRegisteredDietitianResponse>(dietitian);
                Log.Information(" Deleted Deititian Response {@Response}", Response);
            }
            else
            {
                message = DoesNotExistStr;
            }
            return true;
        }

        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            List<NonRegisteredDietitianResponse> Response = new();
            expression = v => v.IsDeleted != true;
            List<NonRegisteredDietitian> dietitians = new();

            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new NonRegisteredDietitian(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<NonRegisteredDietitian>().CountAsync(expression);
            Log.Information(" Non Registered Dietitian Count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                dietitians = _repositoryFactory.GetRepository<NonRegisteredDietitian>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();

                if (dietitians != null)
                {
                    Response = _mapper.Map<List<NonRegisteredDietitian>, List<NonRegisteredDietitianResponse>>(dietitians);
                    Log.Information("List of Non Registered Dietitian Response {@Response}", Response);
                }
            }
            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = dietitians,
                EntityResponse = Response
            };
        }

        public async Task<EntityResponseModel?> UpdateAsync(IAuditableRequest model)
        {
            Log.Information("Update current Dietitian {@model}", model);
            NonRegisteredDietitianResponse? Response = new();
            expression = v => v.IsDeleted != true;
            NonRegisteredDietitian? dietitian = new();
            specification = new BaseSpecification<NonRegisteredDietitian>(expression);
            var message = string.Empty;
            NonRegisteredDietitianRequest Request = (NonRegisteredDietitianRequest)model;
            var existingdietitian = _repositoryFactory.GetRepository<NonRegisteredDietitian>().Find(specification).Where(x => x.Id == Request.id).ToList();
            if (existingdietitian.IsNullOrAny())
            {
                dietitian = existingdietitian?.FirstOrDefault();
                _mapper.Map(Request, dietitian);
                if (await _repositoryFactory.GetRepository<NonRegisteredDietitian>().UpdateAsync(dietitian))
                {
                    Response = _mapper.Map<NonRegisteredDietitian, NonRegisteredDietitianResponse>(dietitian);
                    Log.Information(" Updated Dietitian Response {@Response}", Response);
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
                Entity = dietitian,
                EntityResponse = Response
            };
        }
    }
}
