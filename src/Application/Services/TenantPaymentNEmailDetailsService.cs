using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.TenantPaymentNEmailDetails;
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
    public class TenantPaymentNEmailDetailsService : ITenantPaymentNEmailDetailsService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private Expression<Func<TenantPaymentNEmailDetails, bool>> expression;
        private BaseSpecification<TenantPaymentNEmailDetails> specification;
        private const string AlreadyExistsStr = "TenantPaymentNEmailDetails already exists";
        private const string DoesNotExistStr = "TenantPaymentNEmailDetails does not exist";
        private const string idStr = "id";
        private int pageSize = 10;
        private int pageNumber = 0;

        public TenantPaymentNEmailDetailsService(IRepositoryFactory repositoryFactory,
            IMapper mapper)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
            expression = v => v.IsDeleted != true;
            specification = new BaseSpecification<TenantPaymentNEmailDetails>(expression);
        }

        public async Task<EntityResponseModel?> UpsertAsync(IAuditableRequest model)
        {
            expression = v => v.IsDeleted != true;
            specification = new BaseSpecification<TenantPaymentNEmailDetails>(expression);
            TenantPaymentNEmailDetailsRequest tDetailRequest = (TenantPaymentNEmailDetailsRequest)model;

            var existingDetailsCount = await _repositoryFactory.GetRepository<TenantPaymentNEmailDetails>().Find(specification).Where(x => x.TenantId == tDetailRequest.TenantId).CountAsync();
            if (existingDetailsCount > 0)
            {
                return await UpdateAsync(model);
            }
            else
            {
                return await CreateAsync(model);
            }
        }
        public async Task<EntityResponseModel?> UpdateAsync(IAuditableRequest model)
        {
            Log.Information("Update TenantPaymentNEmailDetails {@model}", model);
            TenantPaymentNEmailDetailsResponse response = new();
            TenantPaymentNEmailDetails tDetails = new();
            expression = v => v.IsDeleted != true;
            specification = new BaseSpecification<TenantPaymentNEmailDetails>(expression);
            var message = string.Empty;
            TenantPaymentNEmailDetailsRequest tDetailRequest = (TenantPaymentNEmailDetailsRequest)model;

            var existingDetails = _repositoryFactory.GetRepository<TenantPaymentNEmailDetails>().Find(specification).Where(x => x.TenantId == tDetailRequest.TenantId).ToList();


            if (existingDetails.IsNullOrAny())
            {
                tDetails = existingDetails.FirstOrDefault();
                _mapper.Map(tDetailRequest, tDetails);
                if (await _repositoryFactory.GetRepository<TenantPaymentNEmailDetails>().UpdateAsync(tDetails))
                {
                    response = _mapper.Map<TenantPaymentNEmailDetails, TenantPaymentNEmailDetailsResponse>(tDetails);
                    Log.Information("Updated TenantPaymentNEmailDetails Response {@response}", response);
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
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(response, message),
                Entity = tDetails,
                EntityResponse = response
            };
        }

        public async Task<EntityResponseModel?> CreateAsync(IAuditableRequest model)
        {
            Log.Information("Create New TenantPaymentNEmailDetails{@model}", model);

            TenantPaymentNEmailDetailsResponse? response = new();
            TenantPaymentNEmailDetails tDetails = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            var tDetailRequest = (TenantPaymentNEmailDetailsRequest)model;
            specification = new BaseSpecification<TenantPaymentNEmailDetails>(expression);
            var existingDetailsCount = await _repositoryFactory.GetRepository<TenantPaymentNEmailDetails>().Find(specification).Where(x => x.TenantId == tDetailRequest.TenantId).CountAsync();
            if (existingDetailsCount == 0)
            {
                tDetails = _mapper.Map<TenantPaymentNEmailDetailsRequest, TenantPaymentNEmailDetails>(tDetailRequest);
                await _repositoryFactory.GetRepository<TenantPaymentNEmailDetails>().AddAsync(tDetails);

                response = _mapper.Map<TenantPaymentNEmailDetails, TenantPaymentNEmailDetailsResponse>(tDetails);
                Log.Information(" TenantPaymentNEmailDetails created of {@response}", response);
            }
            else
            {
                message = AlreadyExistsStr;
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(response, message),
                Entity = tDetails,
                EntityResponse = response
            };
            return entityResponseModel;
        }

        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            List<TenantPaymentNEmailDetailsResponse> responses = new();
            List<TenantPaymentNEmailDetails> tDetails = new();
            expression = v => v.IsDeleted != true;
            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new TenantPaymentNEmailDetails(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<TenantPaymentNEmailDetails>().CountAsync(expression);
            Log.Information("TenantPaymentNEmailDetails Count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                tDetails = _repositoryFactory.GetRepository<TenantPaymentNEmailDetails>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();

                if (tDetails != null)
                {
                    responses = _mapper.Map<List<TenantPaymentNEmailDetails>, List<TenantPaymentNEmailDetailsResponse>>(tDetails);
                    Log.Information("List of TenantPaymentNEmailDetails Response {@responses}", responses);
                }
            }

            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(responses, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = tDetails,
                EntityResponse = responses
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            Log.Information("Delete TenantPaymentNEmailDetails with id {@id}", id);

            TenantPaymentNEmailDetailsResponse response = new();
            TenantPaymentNEmailDetails? tDetails = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            specification = new BaseSpecification<TenantPaymentNEmailDetails>(expression);
            var existingDetails = _repositoryFactory.GetRepository<TenantPaymentNEmailDetails>().Find(specification).Where(x => x.Id == id).ToList();

            if (existingDetails.IsNullOrAny())
            {
                tDetails = existingDetails.FirstOrDefault();
                tDetails.IsDeleted = true;
                await _repositoryFactory.GetRepository<TenantPaymentNEmailDetails>().UpdateAsync(tDetails);

                response = _mapper.Map<TenantPaymentNEmailDetails, TenantPaymentNEmailDetailsResponse>(tDetails);
                Log.Information("Deleted TenantPaymentNEmailDetails response {@response}", response);
            }
            else
            {
                message = DoesNotExistStr;
            }
            return true;
        }
        #region Private Methods
        private ISpecification<TenantPaymentNEmailDetails> GetSpecification(Expression<Func<TenantPaymentNEmailDetails, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<TenantPaymentNEmailDetails>(expression);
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



        #endregion

    }
}
