using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.AcknowledgeDocuments;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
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
    public class AcknowledgeDocumentsService : IAcknowledgeDocumentsService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private Expression<Func<AcknowledgeDocuments, bool>> expression;
        private BaseSpecification<AcknowledgeDocuments> specification;
        private const string AlreadyExitStr = "Document already Exist";
        private const string DoesNotExistStr = "Document does not exist";

        private int pageSize = 10;
        private int pageNumber = 0;
        public AcknowledgeDocumentsService(IRepositoryFactory repositoryFactory,
             IMapper mapper)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
        }

        private ISpecification<AcknowledgeDocuments> GetSpecification(Expression<Func<AcknowledgeDocuments, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<AcknowledgeDocuments>(expression);
            specification.IncludeExp = p => p.Include(o => o.SpecificDocuments);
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
        public async Task<EntityResponseModel> GetAsync(FilterCondition? filterCondition = null)
        {
            List<AcknowledgeDocumentsResponse> Response = new();
            List<AcknowledgeDocuments> documents = new();
            expression = v => v.IsDeleted != true;
            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new AcknowledgeDocuments(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<AcknowledgeDocuments>().CountAsync(expression);
            Log.Information($"AcknowledgeDocuments Count: ", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                documents = _repositoryFactory.GetRepository<AcknowledgeDocuments>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();

                if (documents != null)
                {
                    Response = _mapper.Map<List<AcknowledgeDocuments>, List<AcknowledgeDocumentsResponse>>(documents);
                    Log.Information("AcknowledgeDocuments get the response", Response.FirstOrDefault());
                }
            }
            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = documents,
                EntityResponse = Response
            };
        }

        public async Task<EntityResponseModel> UpdateAsync(IAuditableRequest[] models)
        {
            Log.Information("Update current AcknowledgeDocuments{@model}", models);
            List<AcknowledgeDocumentsResponse> acknowledgeDocumentsResponses = new List<AcknowledgeDocumentsResponse>();
            List<AcknowledgeDocuments> ackDocument = new List<AcknowledgeDocuments>();
            AcknowledgeDocumentsRequest[] acknowledgeDocumentsRequests = (AcknowledgeDocumentsRequest[])models;
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            foreach (var model in models)
            {
                UpdateAcknowledgeDocumentsRequest Request = (UpdateAcknowledgeDocumentsRequest)model;
                specification = new BaseSpecification<AcknowledgeDocuments>(expression);

                var existingAckDocuments = _repositoryFactory.GetRepository<AcknowledgeDocuments>().Find(specification).Where(x => x.Id == Request.id).ToList();
                if (existingAckDocuments.IsNullOrAny())
                {
                    var tempAckdoc = existingAckDocuments?.FirstOrDefault();
                    if (Request.IsChecked == true)
                    {
                        tempAckdoc.IsChecked = Request.IsChecked;
                        tempAckdoc.TimeStamp = DateTime.Now;
                        await _repositoryFactory.GetRepository<AcknowledgeDocuments>().UpdateAsync(tempAckdoc);
                    }
                    else
                    {
                        message = "Read the document and Acknowledge";
                    }
                    ackDocument.Add(tempAckdoc);
                }
                else
                {
                    message = DoesNotExistStr;
                }
            }
            acknowledgeDocumentsResponses = _mapper.Map<List<AcknowledgeDocuments>, List<AcknowledgeDocumentsResponse>>(ackDocument);

            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(acknowledgeDocumentsResponses, message),
                Entity = ackDocument,
                EntityResponse = acknowledgeDocumentsResponses
            };
        }

        public async Task<EntityResponseModel> CreateAsync(IAuditableRequest[] models)
        {
            Log.Information("Create New AcknowledgeDocuments{@model}", models);

            AcknowledgeDocumentsResponse? response = new();
            List<AcknowledgeDocumentsResponse> acknowledgeDocumentsResponses = new List<AcknowledgeDocumentsResponse>();
            AcknowledgeDocuments documents = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            foreach (var model in models)
            {
                var request = (AcknowledgeDocumentsRequest)model;
                specification = new BaseSpecification<AcknowledgeDocuments>(expression);
                var existingDevice = await _repositoryFactory.GetRepository<AcknowledgeDocuments>().Find(specification).Where(x => x.Id == request.id).CountAsync();
                if (existingDevice == 0)
                {
                    documents = _mapper.Map<AcknowledgeDocumentsRequest, AcknowledgeDocuments>(request);
                    await _repositoryFactory.GetRepository<AcknowledgeDocuments>().AddAsync(documents);
                    response = _mapper.Map<AcknowledgeDocuments, AcknowledgeDocumentsResponse>(documents);
                    acknowledgeDocumentsResponses.Add(response);
                    Log.Information("AcknowledgeDocument Response", response);
                }
                else
                {
                    message = AlreadyExitStr;
                }
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(acknowledgeDocumentsResponses, message),
                Entity = documents,
                EntityResponse = acknowledgeDocumentsResponses
            };
            return entityResponseModel;
        }

        #region NotImplemented
        public Task<EntityResponseModel> CreateAsync(IAuditableRequest model)
        {

            throw new NotImplementedException();

        }

        public Task<bool> DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<EntityResponseModel> UpdateAsync(IAuditableRequest model)
        {
            throw new NotImplementedException();
        }
        #endregion
    }
}
