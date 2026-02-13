using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.Pipeline;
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
    public class PipelineService : IPipelineService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private BaseSpecification<Pipeline> specification;
        private Expression<Func<Pipeline, bool>> expression = v => v.IsDeleted != true;
        private const string AlreadyExistsStr = "Pipeline already exists";
        private const string DoesNotExistStr = "Pipeline does not exist";

        private int pageSize = 10;
        private int pageNumber = 0;
        public PipelineService(IRepositoryFactory repositoryFactory,
            IMapper mapper, IHttpContextAccessor httpContextAccessor)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;

            _httpContextAccessor = httpContextAccessor;

        }
        public async Task<EntityResponseModel?> UpdateAsync(IAuditableRequest model)
        {
            Log.Information("Update Pipeline {@model}", model);
            PipelineResponse? pipelineResponse = new();
            expression = v => v.IsDeleted != true;
            Pipeline? pipeline = new();
            specification = new BaseSpecification<Pipeline>(expression);
            var message = string.Empty;
            PipelineRequest pipelineRequest = (PipelineRequest)model;

            var existingDetails = _repositoryFactory.GetRepository<Pipeline>().Find(specification).Where(x => x.Id == pipelineRequest.id).ToList();

            if (existingDetails.IsNullOrAny())
            {
                pipeline = existingDetails?.FirstOrDefault();
                pipeline.PipelineTitle = pipelineRequest.PipelineTitle;
                pipeline.AssociatedStages = JsonConvert.SerializeObject(pipelineRequest.AssociatedStages);
                if (await _repositoryFactory.GetRepository<Pipeline>().UpdateAsync(pipeline))
                {
                    pipelineResponse = _mapper.Map<Pipeline, PipelineResponse>(pipeline);
                    Log.Information(" Updated Pipeline Response {@Response}", pipelineResponse);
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
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(pipelineResponse, message),
                Entity = pipeline,
                EntityResponse = pipelineResponse
            };
        }

        public async Task<EntityResponseModel?> CreateAsync(IAuditableRequest model)
        {
            Log.Information("Create New Pipeline {@model}", model);

            PipelineResponse? pipelineResponse = new();
            expression = v => v.IsDeleted != true;
            Pipeline? pipeline = new();
            specification = new BaseSpecification<Pipeline>(expression);
            var message = string.Empty;
            var pipelineRequest = (PipelineRequest)model;
            var existingDetails = await _repositoryFactory.GetRepository<Pipeline>().Find(specification).Where(x => x.Id == pipelineRequest.id).CountAsync();
            if (existingDetails == 0)
            {
                pipeline = _mapper.Map<PipelineRequest, Pipeline>(pipelineRequest);
                await _repositoryFactory.GetRepository<Pipeline>().AddAsync(pipeline);

                pipelineResponse = _mapper.Map<Pipeline, PipelineResponse>(pipeline);
                Log.Information("Created Pipeline of {@Response}", pipelineResponse);

            }
            else
            {
                message = AlreadyExistsStr;
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(pipelineResponse, message),
                Entity = pipeline,
                EntityResponse = pipelineResponse
            };
            return entityResponseModel;
        }
        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            List<PipelineResponse> pipelineResponses = new();
            expression = v => v.IsDeleted != true;
            List<Pipeline> pipelines = new();

            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new Pipeline(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<Pipeline>().CountAsync(expression);
            Log.Information(" Pipeline Count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                pipelines = _repositoryFactory.GetRepository<Pipeline>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();

                if (pipelines != null)
                {
                    pipelineResponses = _mapper.Map<List<Pipeline>, List<PipelineResponse>>(pipelines);
                    Log.Information("List of Pipeline Response {@Response}", pipelineResponses);
                }
            }

            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(pipelineResponses, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = pipelines,
                EntityResponse = pipelineResponses
            };
        }
        public Task<bool> DeleteAsync(int id)
        {
            throw new NotImplementedException();

        }
        private ISpecification<Pipeline> GetSpecification(Expression<Func<Pipeline, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<Pipeline>(expression);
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
    }
}





























