using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.MarketingTemplate;
using Naava.Application.Helpers;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.Core.Entities;
using Naava.Infrastructure.Repository.Interfaces;
using Naava.Infrastructure.Specifications;
using Naava.Infrastructure.Specifications.Interfaces;
using Serilog;
using System.Linq.Expressions;
using System.Text;

namespace Naava.Application.Services
{
    public class MarketingTemplateService : IMarketingTemplateService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private BaseSpecification<MarketingTemplate> specification;
        private Expression<Func<MarketingTemplate, bool>> expression;

        private const string AlreadyExistsStr = "MarketingTemplate already exists";
        private const string DoesNotExistStr = "MarketingTemplate  does not exist";

        private int pageSize = 10;
        private int pageNumber = 0;

        public MarketingTemplateService(IRepositoryFactory repositoryFactory,
            IMapper mapper)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
        }

        public async Task<EntityResponseModel> UpdateAsync(IAuditableRequest model)
        {
            Log.Information("Update MarketingTemplate {@model}", model);
            MarketingTemplateResponse? response = new();
            MarketingTemplate? marketingTemplate = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            MarketingTemplateRequest request = (MarketingTemplateRequest)model;
            specification = new BaseSpecification<MarketingTemplate>(expression);
            var existingDetails = _repositoryFactory.GetRepository<MarketingTemplate>().Find(specification).Where(x => x.Id == request.id).ToList();
            if (existingDetails.IsNullOrAny())
            {
                marketingTemplate = existingDetails?.FirstOrDefault();
                _mapper.Map(request, marketingTemplate);
                if (await _repositoryFactory.GetRepository<MarketingTemplate>().UpdateAsync(marketingTemplate))
                {
                    response = _mapper.Map<MarketingTemplate, MarketingTemplateResponse>(marketingTemplate);
                    Log.Information("Updated MarketingTemplate response {@response}", response);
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
                Entity = marketingTemplate,
                EntityResponse = response
            };
        }

        public async Task<EntityResponseModel?> CreateAsync(IAuditableRequest model)
        {
            Log.Information("Create New MarketingTemplate{@model}", model);

            MarketingTemplateResponse? response = new();
            MarketingTemplate? marketingTemplate = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            var request = (MarketingTemplateRequest)model;
            specification = new BaseSpecification<MarketingTemplate>(expression);
            var existingDetails = await _repositoryFactory.GetRepository<MarketingTemplate>().Find(specification).Where(x => x.Id == request.id).CountAsync();
            if (existingDetails == 0)
            {
                marketingTemplate = _mapper.Map<MarketingTemplateRequest, MarketingTemplate>(request);
                await _repositoryFactory.GetRepository<MarketingTemplate>().AddAsync(marketingTemplate);

                response = _mapper.Map<MarketingTemplate, MarketingTemplateResponse>(marketingTemplate);
                Log.Information(" Created MarketingTemplate of {@response}", response);
            }
            else
            {
                message = AlreadyExistsStr;
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(response, message),
                Entity = marketingTemplate,
                EntityResponse = response
            };
            return entityResponseModel;
        }

        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            List<MarketingTemplateResponse> responses = new();
            List<MarketingTemplate> marketingTemplate = new();
            expression = v => v.IsDeleted != true;

            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new MarketingTemplate(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<MarketingTemplate>().CountAsync(expression);
            Log.Information(" MarketingTemplate Count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                marketingTemplate = _repositoryFactory.GetRepository<MarketingTemplate>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();

                if (marketingTemplate != null)
                {
                    responses = _mapper.Map<List<MarketingTemplate>, List<MarketingTemplateResponse>>(marketingTemplate);
                    Log.Information("List of MarketingTemplate Response {@responses}", responses);
                }
            }

            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(responses, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = marketingTemplate,
                EntityResponse = responses
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            Log.Information("Delete MarketingTemplate with id {@id}", id);

            MarketingTemplateResponse? response = new();
            MarketingTemplate? marketingTemplate = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            specification = new BaseSpecification<MarketingTemplate>(expression);
            var existingDetails = _repositoryFactory.GetRepository<MarketingTemplate>().Find(specification).Where(x => x.Id == id).ToList();
            if (existingDetails.IsNullOrAny())
            {
                marketingTemplate = existingDetails?.FirstOrDefault();
                marketingTemplate.IsDeleted = true;
                await _repositoryFactory.GetRepository<MarketingTemplate>().UpdateAsync(marketingTemplate);

                response = _mapper.Map<MarketingTemplate, MarketingTemplateResponse>(marketingTemplate);
                Log.Information("Check the Response which has been Deleted from current MarketingTemplate {@response}", response);
            }
            else
            {
                message = DoesNotExistStr;
            }
            return true;
        }

        public async Task<EntityResponseModel> GetTemplatePDF(int id)
        {
            var htmlcontent = (List<MarketingTemplateResponse>)(await GetAsync()).APIResponse.data;
            var matchingTemplate = htmlcontent.Where(x => x.id == id).FirstOrDefault();
            var message = string.Empty;
            string response = null;
            if (matchingTemplate != null)
            {
                var item = matchingTemplate.templatedetails;
                var base64EncodedBytes = Convert.FromBase64String(item.ToString());
                response = Encoding.UTF8.GetString(base64EncodedBytes);
            }
            else
            {
                message = DoesNotExistStr;
            }
            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(response, message),
                Entity = null,
                EntityResponse = response
            };
            return entityResponseModel;
        }
        #region Private Methods
        private ISpecification<MarketingTemplate> GetSpecification(Expression<Func<MarketingTemplate, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<MarketingTemplate>(expression);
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
