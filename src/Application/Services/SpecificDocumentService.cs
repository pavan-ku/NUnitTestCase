using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.RoleSpecificDocument;
using Naava.Application.DTO.SpecificDocuments;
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
    public class SpecificDocumentService : ISpecificDocumentService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private readonly IRoleSpecificDocumentService _roleSpecificDocumentService;
        private BaseSpecification<SpecificDocuments> specification;
        private Expression<Func<SpecificDocuments, bool>> expression;

        private const string AlreadyExistsStr = "SpecificDocument already exists";
        private const string DoesNotExistStr = "SpecificDocument does not exist";
        private int pageSize = 10;
        private int pageNumber = 0;

        public SpecificDocumentService(IRepositoryFactory repositoryFactory,
             IMapper mapper, IRoleSpecificDocumentService roleSpecificDocumentService)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
            _roleSpecificDocumentService = roleSpecificDocumentService;
        }

        private ISpecification<SpecificDocuments> GetSpecification(Expression<Func<SpecificDocuments, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<SpecificDocuments>(expression);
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
            Log.Information("Create new SpecificDocuments {@model}", model);
            SpecificDocumentsResponse? Response = new();
            SpecificDocuments? document = new();
            RoleSpecificDocumentRequest roleSpecificDocumentRequest = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            var Request = (SpecificDocumentsRequest)model;
            specification = new BaseSpecification<SpecificDocuments>(expression);
            var existingDetails = await _repositoryFactory.GetRepository<SpecificDocuments>().Find(specification).Where(x => x.Id == Request.id).CountAsync();
            if (existingDetails == 0)
            {
                document = _mapper.Map<SpecificDocumentsRequest, SpecificDocuments>(Request);
                await _repositoryFactory.GetRepository<SpecificDocuments>().AddAsync(document);
                Log.Information("Create document from SpecificDocuments {@document}", document);
                if (Request.RoleId != null)
                {
                    roleSpecificDocumentRequest.SpecificDocumentId = document.Id;
                    roleSpecificDocumentRequest.RoleId = (Guid)Request.RoleId;
                    var result = _roleSpecificDocumentService.CreateAsync(roleSpecificDocumentRequest);
                }
                Response = _mapper.Map<SpecificDocuments, SpecificDocumentsResponse>(document);
                Log.Information(" SpecificDocuments created of {@Response}", Response);
            }
            else
            {
                message = AlreadyExistsStr;
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, message),
                Entity = document,
                EntityResponse = Response
            };
            return entityResponseModel;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            Log.Information("Deleting current SpecificDocuments with id {@id}", id);
            SpecificDocumentsResponse? Response = new();
            SpecificDocuments? reference = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            specification = new BaseSpecification<SpecificDocuments>(expression);
            var existingDetails = _repositoryFactory.GetRepository<SpecificDocuments>().Find(specification).Where(x => x.Id == id).ToList();

            if (existingDetails.IsNullOrAny())
            {
                reference = existingDetails?.FirstOrDefault();
                reference.IsDeleted = true;
                await _repositoryFactory.GetRepository<SpecificDocuments>().UpdateAsync(reference);

                Response = _mapper.Map<SpecificDocuments, SpecificDocumentsResponse>(reference);
                Log.Information("Deleted SpecificDocuments Response {@Response}", Response);
            }
            else
            {
                message = DoesNotExistStr;
            }
            return true;
        }

        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            List<SpecificDocumentsResponse> Response = new();
            List<SpecificDocuments> documents = new();
            expression = v => v.IsDeleted != true;
            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new SpecificDocuments(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<SpecificDocuments>().CountAsync(expression);
            Log.Information("SpecificDocuments count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                documents = _repositoryFactory.GetRepository<SpecificDocuments>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();
                Log.Information("List of documents from SpecificDocuments {@documents}", documents.FirstOrDefault());

                if (documents != null)
                {
                    Response = _mapper.Map<List<SpecificDocuments>, List<SpecificDocumentsResponse>>(documents);
                    Log.Information("List of Response from SpecificDocuments {@Response}", Response.FirstOrDefault());
                }
            }
            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = documents,
                EntityResponse = Response
            };
        }

        public async Task<EntityResponseModel?> UpdateAsync(IAuditableRequest model)
        {
            Log.Information("Updating current SpecificDocuments {@model}", model);
            SpecificDocumentsResponse? Response = new();
            SpecificDocuments? document = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            SpecificDocumentsRequest Request = (SpecificDocumentsRequest)model;
            specification = new BaseSpecification<SpecificDocuments>(expression);
            var existingDetails = _repositoryFactory.GetRepository<SpecificDocuments>().Find(specification).Where(x => x.Id == Request.id).ToList();
            if (existingDetails.IsNullOrAny())
            {
                document = existingDetails?.FirstOrDefault();
                _mapper.Map(Request, document);
                if (await _repositoryFactory.GetRepository<SpecificDocuments>().UpdateAsync(document))
                {
                    Response = _mapper.Map<SpecificDocuments, SpecificDocumentsResponse>(document);
                    Log.Information("Updated SpecificDocuments Response {@Response}", Response);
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
                Entity = document,
                EntityResponse = Response
            };
        }
    }
}
