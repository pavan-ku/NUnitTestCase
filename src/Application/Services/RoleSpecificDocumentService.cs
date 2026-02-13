using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.ReferenceChecks;
using Naava.Application.DTO.RoleSpecificDocument;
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
    public class RoleSpecificDocumentService : IRoleSpecificDocumentService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private BaseSpecification<RoleSpecificDocuments> specification;
        private Expression<Func<RoleSpecificDocuments, bool>> expression;
        private const string AlreadyExistsStr = "RoleSpecificDocument already exists";
        private const string DoesNotExistStr = "RoleSpecificDocument does not exist";

        private int pageSize = 10;
        private int pageNumber = 0;

        public RoleSpecificDocumentService(IRepositoryFactory repositoryFactory,
             IMapper mapper)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
        }

        private ISpecification<RoleSpecificDocuments> GetSpecification(Expression<Func<RoleSpecificDocuments, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<RoleSpecificDocuments>(expression);
            specification.IncludeExp = p => p.Include(q => q.SpecificDocument);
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
            Log.Information("Create RoleSpecificDocuments {@model}", model);
            RoleSpecificDocumentResponse? Response = new();
            RoleSpecificDocuments? reference = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            var Request = (RoleSpecificDocumentRequest)model;
            specification = new BaseSpecification<RoleSpecificDocuments>(expression);
            var existingDetails = await _repositoryFactory.GetRepository<RoleSpecificDocuments>().Find(specification).Where(x => x.Id == Request.id).CountAsync();
            if (existingDetails == 0)
            {
                reference = _mapper.Map<RoleSpecificDocumentRequest, RoleSpecificDocuments>(Request);
                await _repositoryFactory.GetRepository<RoleSpecificDocuments>().AddAsync(reference);

                Response = _mapper.Map<RoleSpecificDocuments, RoleSpecificDocumentResponse>(reference);
                Log.Information("RoleSpecificDocuments created of {@Response}", Response);

            }
            else
            {
                message = AlreadyExistsStr;
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, message),
                Entity = reference,
                EntityResponse = Response
            };
            return entityResponseModel;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            Log.Information("Deleting current RoleSpecificDocuments {@id}", id);
            RoleSpecificDocumentResponse? Response = new();
            RoleSpecificDocuments? reference = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            specification = new BaseSpecification<RoleSpecificDocuments>(expression);
            var existingDetails = _repositoryFactory.GetRepository<RoleSpecificDocuments>().Find(specification).Where(x => x.Id == id).ToList();

            if (existingDetails.IsNullOrAny())
            {
                reference = existingDetails?.FirstOrDefault();
                reference.IsDeleted = true;
                await _repositoryFactory.GetRepository<RoleSpecificDocuments>().UpdateAsync(reference);

                Response = _mapper.Map<RoleSpecificDocuments, RoleSpecificDocumentResponse>(reference);
                Log.Information(" Deleted RoleSpecificDocuments Response  {@Response}", Response);

            }
            else
            {
                message = DoesNotExistStr;
            }
            return true;
        }

        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            List<RoleSpecificDocumentResponse> Response = new();
            List<RoleSpecificDocuments> references = new();
            expression = v => v.IsDeleted != true;

            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new RoleSpecificDocuments(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<RoleSpecificDocuments>().CountAsync(expression);
            Log.Information("RoleSpecificDocuments count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                references = _repositoryFactory.GetRepository<RoleSpecificDocuments>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();
                Log.Information("List of RoleSpecificDocuments references {@references}", references.FirstOrDefault());

                if (references != null)
                {
                    Response = _mapper.Map<List<RoleSpecificDocuments>, List<RoleSpecificDocumentResponse>>(references);
                    Log.Information("List of RoleSpecificDocuments Response {@Response}", Response.FirstOrDefault());

                }
            }
            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = references,
                EntityResponse = Response
            };
        }

        public async Task<EntityResponseModel?> UpdateAsync(IAuditableRequest model)
        {
            Log.Information("Update RoleSpecificDocuments {@model}", model);
            RoleSpecificDocumentResponse? Response = new();
            RoleSpecificDocuments? reference = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            ReferenceChecksRequest Request = (ReferenceChecksRequest)model;
            specification = new BaseSpecification<RoleSpecificDocuments>(expression);
            var existingDetails = _repositoryFactory.GetRepository<RoleSpecificDocuments>().Find(specification).Where(x => x.Id == Request.id).ToList();
            if (existingDetails.IsNullOrAny())
            {
                reference = existingDetails?.FirstOrDefault();
                _mapper.Map(Request, reference);
                if (await _repositoryFactory.GetRepository<RoleSpecificDocuments>().UpdateAsync(reference))
                {
                    Response = _mapper.Map<RoleSpecificDocuments, RoleSpecificDocumentResponse>(reference);
                    Log.Information("Updated RoleSpecificDocuments Response  {@Response}", Response);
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
                Entity = reference,
                EntityResponse = Response
            };
        }
    }
}
