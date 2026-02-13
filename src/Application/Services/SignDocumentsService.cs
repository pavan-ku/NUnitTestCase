using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.SignDocuments;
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
    public class SignDocumentsService : ISignDocuments
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private BaseSpecification<SignDocuments> specification;
        private Expression<Func<SignDocuments, bool>> expression;
        private const string AlreadyExistsStr = "SignDocuments already exists";
        private const string DoesNotExistStr = "SignDocuments does not exist";

        private int pageSize = 10;
        private int pageNumber = 0;

        public SignDocumentsService(IRepositoryFactory repositoryFactory,
            IMapper mapper)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
        }

        public async Task<EntityResponseModel?> UpdateAsync(IAuditableRequest model)
        {
            Log.Information("Update SignDocuments {@model}", model);
            SignDocumentsResponse response = new();
            SignDocuments signDocuments = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            SignDocumentsRequest request = (SignDocumentsRequest)model;
            specification = new BaseSpecification<SignDocuments>(expression);
            var existingDetails = _repositoryFactory.GetRepository<SignDocuments>().Find(specification).Where(x => x.Id == request.id).ToList();

            if (existingDetails.IsNullOrAny())
            {
                signDocuments = existingDetails?.FirstOrDefault();
                if (await _repositoryFactory.GetRepository<SignDocuments>().UpdateAsync(signDocuments))
                {
                    response = _mapper.Map<SignDocuments
                        , SignDocumentsResponse>(signDocuments);
                    Log.Information("Updated SignDocuments Response {@response}", response);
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
                Entity = signDocuments,
                EntityResponse = response
            };
        }

        public async Task<EntityResponseModel?> CreateAsync(IAuditableRequest model)
        {
            Log.Information("Create New signDocuments {@model}", model);

            SignDocumentsResponse? response = new();
            SignDocuments signdocuments = new();
            var message = string.Empty;
            expression = v => v.IsDeleted != true;
            var signdocumentrequest = (SignDocumentsRequest)model;
            specification = new BaseSpecification<SignDocuments>(expression);
            var existingDetails = await _repositoryFactory.GetRepository<SignDocuments>().Find(specification).Where(x => x.Id == signdocumentrequest.id).CountAsync();
            if (existingDetails == 0)
            {
                signdocuments = _mapper.Map<SignDocumentsRequest, SignDocuments>(signdocumentrequest);
                await _repositoryFactory.GetRepository<SignDocuments>().AddAsync(signdocuments);

                response = _mapper.Map<SignDocuments, SignDocumentsResponse>(signdocuments);
                Log.Information("SignDocuments created of {@response}", response);

            }
            else
            {
                message = AlreadyExistsStr;
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(response, message),
                Entity = signdocuments,
                EntityResponse = response
            };
            return entityResponseModel;
        }

        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            List<SignDocumentsResponse> responses = new();
            List<SignDocuments> signDocuments = new();
            expression = v => v.IsDeleted != true;
            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new SignDocuments(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<SignDocuments>().CountAsync(expression);
            Log.Information(" SignDocuments count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                signDocuments = _repositoryFactory.GetRepository<SignDocuments>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();
                Log.Information("List of signDocuments from SignDocuments {@signDocuments}", signDocuments.FirstOrDefault());

                if (signDocuments != null)
                {
                    responses = _mapper.Map<List<SignDocuments>, List<SignDocumentsResponse>>(signDocuments);
                    Log.Information("List of responses from SignDocuments  {@responses}", responses.FirstOrDefault());
                }
            }

            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(responses, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = signDocuments,
                EntityResponse = responses
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            Log.Information("Delete Location with id {@id}", id);

            SignDocumentsResponse response = new();
            SignDocuments signdocuments = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            specification = new BaseSpecification<SignDocuments>(expression);
            var existingDetails = _repositoryFactory.GetRepository<SignDocuments>().Find(specification).Where(x => x.Id == id).ToList();

            if (existingDetails.IsNullOrAny())
            {
                signdocuments = existingDetails?.FirstOrDefault();
                signdocuments.IsDeleted = true;
                await _repositoryFactory.GetRepository<SignDocuments>().UpdateAsync(signdocuments);

                response = _mapper.Map<SignDocuments, SignDocumentsResponse>(signdocuments);
                Log.Information("{@response} SignDocuments deleted ", response);
            }
            else
            {
                message = DoesNotExistStr;
            }
            return true;
        }
        #region Private Methods
        private ISpecification<SignDocuments> GetSpecification(Expression<Func<SignDocuments, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<SignDocuments>(expression);
            // specification.IncludeExp = p => p.Include(o => o.Address);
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
