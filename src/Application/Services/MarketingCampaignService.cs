using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.MarketingCampaign;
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
    public class MarketingCampaignService : IMarketingCampaign
    {

        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private BaseSpecification<MarketingCampaign> specification;
        private Expression<Func<MarketingCampaign, bool>> expression;
        private const string AlreadyExistsStr = "MarketingCampaign already exists";
        private const string DoesNotExistStr = "MarketingCampaign does not exist";

        private int pageSize = 10;
        private int pageNumber = 1;

        public MarketingCampaignService(IRepositoryFactory repositoryFactory,
            IMapper mapper)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
        }

        public async Task<EntityResponseModel?> UpdateAsync(IAuditableRequest model)
        {
            Log.Information("Update MarketingCampaign {@model}", model);
            MarketingCampaignResponse? response = new();
            MarketingCampaign? marketingCampaign = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            MarketingCampaignRequest request = (MarketingCampaignRequest)model;
            specification = new BaseSpecification<MarketingCampaign>(expression);
            var existingDetails = _repositoryFactory.GetRepository<MarketingCampaign>().Find(specification).Where(x => x.Id == request.id).ToList();

            if (existingDetails.IsNullOrAny())
            {
                marketingCampaign = existingDetails?.FirstOrDefault();
                marketingCampaign.Name = request.Name;
                marketingCampaign.StartDate = request.StartDate;
                marketingCampaign.EndDate = request.EndDate;
                marketingCampaign.TemplateId = request.TemplateId;

                if (await _repositoryFactory.GetRepository<MarketingCampaign>().UpdateAsync(marketingCampaign))
                {
                    response = _mapper.Map<MarketingCampaign, MarketingCampaignResponse>(marketingCampaign);
                    Log.Information(" Updated Marketing Campaign Response {@response}", response);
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
                Entity = marketingCampaign,
                EntityResponse = response
            };
        }

        public async Task<EntityResponseModel?> CreateAsync(IAuditableRequest model)
        {
            Log.Information("Create New MarketingCampaign {@model}", model);

            MarketingCampaignResponse? marketingResponse = new();
            MarketingCampaign? marketingCampaign = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            var request = (MarketingCampaignRequest)model;
            specification = new BaseSpecification<MarketingCampaign>(expression);
            var existingDetails = await _repositoryFactory.GetRepository<MarketingCampaign>().Find(specification).Where(x => x.Id == request.id).CountAsync();
            if (existingDetails == 0)
            {
                marketingCampaign = _mapper.Map<MarketingCampaignRequest, MarketingCampaign>(request);
                await _repositoryFactory.GetRepository<MarketingCampaign>().AddAsync(marketingCampaign);

                marketingResponse = _mapper.Map<MarketingCampaign, MarketingCampaignResponse>(marketingCampaign);
                Log.Information(" MarketingCampaign Created of {@marketingResponse}", marketingResponse);
            }
            else
            {
                message = AlreadyExistsStr;
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(marketingResponse, message),
                Entity = marketingCampaign,
                EntityResponse = marketingResponse
            };
            return entityResponseModel;
        }

        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            List<MarketingCampaignResponse> marketingCampaignResponses = new();
            List<MarketingCampaign> marketingCampaigns = new();
            expression = v => v.IsDeleted != true;

            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new MarketingCampaign(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<MarketingCampaign>().CountAsync(expression);
            Log.Information("Marketing Campaign Count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                marketingCampaigns = _repositoryFactory.GetRepository<MarketingCampaign>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();

                if (marketingCampaigns != null)
                {
                    marketingCampaignResponses = _mapper.Map<List<MarketingCampaign>, List<MarketingCampaignResponse>>(marketingCampaigns);
                    Log.Information("List of Marketing Campaign Response  {@marketingCampaignResponses}", marketingCampaignResponses);
                }
            }

            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(marketingCampaignResponses, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = marketingCampaigns,
                EntityResponse = marketingCampaignResponses
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            Log.Information("Delete Marketing Campaign with id {@id}", id);

            MarketingCampaignResponse? response = new();
            MarketingCampaign? marketingCampaign = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            specification = new BaseSpecification<MarketingCampaign>(expression);
            var existingDevice = _repositoryFactory.GetRepository<MarketingCampaign>().Find(specification).Where(x => x.Id == id).ToList();

            if (existingDevice.IsNullOrAny())
            {
                marketingCampaign = existingDevice.FirstOrDefault();
                marketingCampaign.IsDeleted = true;
                await _repositoryFactory.GetRepository<MarketingCampaign>().UpdateAsync(marketingCampaign);

                response = _mapper.Map<MarketingCampaign, MarketingCampaignResponse>(marketingCampaign);
                Log.Information(" Deleted Marketing Campaign Response {@response}", response);
            }
            else
            {
                message = DoesNotExistStr;
            }
            return true;
        }
        #region Private Methods
        private ISpecification<MarketingCampaign> GetSpecification(Expression<Func<MarketingCampaign, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<MarketingCampaign>(expression);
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
