using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.Panel;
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
    public class PanelService : IPanelService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private Expression<Func<Panel, bool>> expression;
        private BaseSpecification<Panel> specification;

        private const string AlreadyExistsStr = "Panel already exists";
        private const string DoesNotExistStr = "Panel does not exist";

        private int pageSize = 10;
        private int pageNumber = 0;

        public PanelService(IRepositoryFactory repositoryFactory,
            IMapper mapper, IHttpContextAccessor httpContextAccessor)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;

            _httpContextAccessor = httpContextAccessor;

        }
        public async Task<EntityResponseModel?> UpdateAsync(IAuditableRequest model)
        {
            Log.Information("Update Panel {@model}", model);
            PanelResponse? panelResponse = new();
            expression = v => v.IsDeleted != true;
            Panel? panel = new();
            specification = new BaseSpecification<Panel>(expression);
            var message = string.Empty;
            PanelRequest surveyRequest = (PanelRequest)model;

            var existingDetails = _repositoryFactory.GetRepository<Panel>().Find(specification).Where(x => x.Id == surveyRequest.id).ToList();

            if (existingDetails.IsNullOrAny())
            {
                panel = existingDetails?.FirstOrDefault();
                if (await _repositoryFactory.GetRepository<Panel>().UpdateAsync(panel))
                {
                    panelResponse = _mapper.Map<Panel
                        , PanelResponse>(panel);
                    Log.Information("Updated Panel Response {@Response}", panelResponse);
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
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(panelResponse, message),
                Entity = panel,
                EntityResponse = panelResponse
            };
        }

        public async Task<EntityResponseModel?> CreateAsync(IAuditableRequest model)
        {
            Log.Information("Create New Panel {@model}", model);

            PanelResponse? surveyResponse = new();
            expression = v => v.IsDeleted != true;
            Panel? survey = new();
            specification = new BaseSpecification<Panel>(expression);
            var message = string.Empty;
            var surveyRequest = (PanelRequest)model;
            var existingDetails = await _repositoryFactory.GetRepository<Panel>().Find(specification).Where(x => x.Id == surveyRequest.id).CountAsync();
            if (existingDetails == 0)
            {
                survey = _mapper.Map<PanelRequest, Panel>(surveyRequest);
                await _repositoryFactory.GetRepository<Panel>().AddAsync(survey);

                surveyResponse = _mapper.Map<Panel, PanelResponse>(survey);
                Log.Information(" Created Panel Response {@Response}", surveyResponse);
            }
            else
            {
                message = AlreadyExistsStr;
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(surveyResponse, message),
                Entity = survey,
                EntityResponse = surveyResponse
            };
            return entityResponseModel;
        }

        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            List<PanelResponse> panelResponses = new();
            expression = v => v.IsDeleted != true;
            List<Panel> panels = new();

            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new Panel(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<Panel>().CountAsync(expression);
            Log.Information(" Panel Count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                panels = _repositoryFactory.GetRepository<Panel>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();

                if (panels != null)
                {
                    panelResponses = _mapper.Map<List<Panel>, List<PanelResponse>>(panels);
                    Log.Information("List of Panel Response {@panelResponses}", panelResponses);
                }
            }

            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(panelResponses, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = panels,
                EntityResponse = panelResponses
            };
        }

        #region Private Methods
        private ISpecification<Panel> GetSpecification(Expression<Func<Panel, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<Panel>(expression);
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

        public Task<bool> DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }
        #endregion
    }
}
