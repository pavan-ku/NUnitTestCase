using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.Survey;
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
    public class SurveyService : ISurveyService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITenantService _tenantService;
        private BaseSpecification<Survey> specification;
        private Expression<Func<Survey, bool>> expression;

        private const string AlreadyExistsStr = "Survey  already exists";
        private const string DoesNotExistStr = "Survey does not exist";
        private int pageSize = 10;
        private int pageNumber = 0;

        public SurveyService(IRepositoryFactory repositoryFactory,
            IMapper mapper)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
        }

        public async Task<EntityResponseModel> UpdateAsync(IAuditableRequest model)
        {
            Log.Information("Update Survey {@model}", model);
            SurveyResponse? surveyResponse = new();
            Survey? survey = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            SurveyRequest surveyRequest = (SurveyRequest)model;
            specification = new BaseSpecification<Survey>(expression);
            var existingDetails = _repositoryFactory.GetRepository<Survey>().Find(specification).Where(x => x.Id == surveyRequest.id).ToList();

            if (existingDetails.IsNullOrAny())
            {
                survey = existingDetails?.FirstOrDefault();
                survey.Name = surveyRequest.Name;
                survey.ShortName = surveyRequest.ShortName;
                survey.Description = surveyRequest.Description;
                survey.Link = surveyRequest.Link;
                survey.TriggerAfter = surveyRequest.TriggerAfter;
                if (await _repositoryFactory.GetRepository<Survey>().UpdateAsync(survey))
                {
                    surveyResponse = _mapper.Map<Survey
                        , SurveyResponse>(survey);
                    Log.Information("Updated Survey response {@model}", surveyResponse);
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
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(surveyResponse, message),
                Entity = survey,
                EntityResponse = surveyResponse
            };
        }

        public async Task<EntityResponseModel?> CreateAsync(IAuditableRequest model)
        {
            Log.Information("Create New Survey {@model}", model);

            SurveyResponse? surveyResponse = new();
            Survey? survey = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            var surveyRequest = (SurveyRequest)model;
            specification = new BaseSpecification<Survey>(expression);
            var existingDetails = await _repositoryFactory.GetRepository<Survey>().Find(specification).Where(x => x.Id == surveyRequest.id).CountAsync();
            if (existingDetails == 0)
            {
                survey = _mapper.Map<SurveyRequest, Survey>(surveyRequest);
                await _repositoryFactory.GetRepository<Survey>().AddAsync(survey);
                surveyResponse = _mapper.Map<Survey, SurveyResponse>(survey);
                Log.Information(" Survey Created of {@model}", surveyResponse);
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
            List<SurveyResponse> surveyResponses = new();
            List<Survey> surveys = new();
            expression = v => v.IsDeleted != true;
            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new Survey(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<Survey>().CountAsync(expression);
            Log.Information($"Count: {count}");

            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                surveys = _repositoryFactory.GetRepository<Survey>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();
                Log.Information("get Survey", surveys);

                if (surveys != null)
                {
                    surveyResponses = _mapper.Map<List<Survey>, List<SurveyResponse>>(surveys);
                    Log.Information("get Survey Reponses", surveyResponses);
                }
            }

            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(surveyResponses, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = surveys,
                EntityResponse = surveyResponses
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            Log.Information("Delete Survey with id {@id}", id);

            SurveyResponse? surveyResponse = new();
            Survey? survey = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            specification = new BaseSpecification<Survey>(expression);
            var existingDetails = _repositoryFactory.GetRepository<Survey>().Find(specification).Where(x => x.Id == id).ToList();
            if (existingDetails.IsNullOrAny())
            {
                survey = existingDetails?.FirstOrDefault();
                survey.IsDeleted = true;
                await _repositoryFactory.GetRepository<Survey>().UpdateAsync(survey);


                surveyResponse = _mapper.Map<Survey, SurveyResponse>(survey);
                Log.Information("Deleted Survey response {@id}", surveyResponse);

            }
            else
            {
                message = DoesNotExistStr;
            }


            return true;
        }
        #region Private Methods
        private ISpecification<Survey> GetSpecification(Expression<Func<Survey, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<Survey>(expression);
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

            Log.Information(specification.ToString());
            return specification;

        }
        #endregion
    }
}
