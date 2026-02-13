using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.SurveyQuestions;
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
    public class SurveyQuestionsService : ISurveyQuestionsService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private BaseSpecification<SurveyQuestions> specification;
        private Expression<Func<SurveyQuestions, bool>> expression;

        private const string AlreadyExistsStr = "SurveyQuestions  already exists";
        private const string DoesNotExistStr = "SurveyQuestions does not exist";
        private int pageSize = 10;
        private int pageNumber = 0;

        public SurveyQuestionsService(IRepositoryFactory repositoryFactory,
            IMapper mapper)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
        }
        public async Task<EntityResponseModel> UpdateAsync(IAuditableRequest[] models)
        {
            Log.Information("Update SurveyQuestions {@model}", models);
            List<SurveyQuestionsResponse>? surveyQuestionsResponses = new List<SurveyQuestionsResponse>();
            SurveyQuestionsResponse? Response = new();
            SurveyQuestions? surveyQuestions = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            foreach (var model in models)
            {
                var surveyQuestionsRequest = (SurveyQuestionsRequest)model;
                specification = new BaseSpecification<SurveyQuestions>(expression);
                var surveyQuestion = _repositoryFactory.GetRepository<SurveyQuestions>().Find(specification).Where(x => x.Id == surveyQuestionsRequest.id).ToList();
                if (!surveyQuestion.IsNullOrAny())
                {
                    surveyQuestions = _mapper.Map<SurveyQuestionsRequest, SurveyQuestions>(surveyQuestionsRequest);
                    if (await _repositoryFactory.GetRepository<SurveyQuestions>().UpdateAsync(surveyQuestions))
                    {

                        Response = _mapper.Map<SurveyQuestions, SurveyQuestionsResponse>(surveyQuestions);
                        Log.Information("Updated SurveyQuestions Response {@Response}", Response);
                        surveyQuestionsResponses.Add(Response);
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
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(surveyQuestionsResponses, message),
                Entity = surveyQuestions,
                EntityResponse = surveyQuestionsResponses
            };
            return entityResponseModel;
        }

        public async Task<EntityResponseModel> CreateAsync(IAuditableRequest[] models)
        {
            Log.Information("Create new SurveyQuestions {@model}", models);
            List<SurveyQuestionsResponse>? surveyQuestionsResponses = new List<SurveyQuestionsResponse>();
            SurveyQuestionsResponse? Response = new();
            SurveyQuestions? surveyQuestions = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            foreach (var model in models)
            {
                var surveyQuestionsRequest = (SurveyQuestionsRequest)model;
                specification = new BaseSpecification<SurveyQuestions>(expression);
                var surveyQuestion = await _repositoryFactory.GetRepository<SurveyQuestions>().Find(specification).Where(x => x.Id == surveyQuestionsRequest.id).CountAsync();
                if (surveyQuestion == 0)
                {
                    surveyQuestions = _mapper.Map<SurveyQuestionsRequest, SurveyQuestions>(surveyQuestionsRequest);
                    await _repositoryFactory.GetRepository<SurveyQuestions>().AddAsync(surveyQuestions);

                    Response = _mapper.Map<SurveyQuestions, SurveyQuestionsResponse>(surveyQuestions);
                    Log.Information(" SurveyQuestions created of {@Response}", Response);
                    surveyQuestionsResponses.Add(Response);
                }
                else
                {
                    message = AlreadyExistsStr;
                }
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(surveyQuestionsResponses, message),
                Entity = surveyQuestions,
                EntityResponse = surveyQuestionsResponses
            };
            return entityResponseModel;
        }

        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            List<SurveyQuestionsResponse> surveyQuestionsResponses = new();
            List<SurveyQuestions> surveyQuestions = new();
            expression = v => v.IsDeleted != true;
            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new SurveyQuestions(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<SurveyQuestions>().CountAsync(expression);
            Log.Information(" SurveyQuestions count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                surveyQuestions = _repositoryFactory.GetRepository<SurveyQuestions>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();
                Log.Information("List of surveyQuestions form SurveyQuestions {@surveyQuestions}", surveyQuestions.FirstOrDefault());
                if (surveyQuestions != null)
                {
                    surveyQuestionsResponses = _mapper.Map<List<SurveyQuestions>, List<SurveyQuestionsResponse>>(surveyQuestions);
                    Log.Information("List of  QuestionnairePattern response {@Response}", surveyQuestionsResponses.FirstOrDefault());
                }
            }
            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(surveyQuestionsResponses, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = surveyQuestions,
                EntityResponse = surveyQuestionsResponses
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            Log.Information("Delete SurveyQuestion with id {@id}", id);

            SurveyQuestionsResponse? surveyQuestionsResponse = new();
            SurveyQuestions? surveyQuestions = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            specification = new BaseSpecification<SurveyQuestions>(expression);
            var surveyquestion = _repositoryFactory.GetRepository<SurveyQuestions>().Find(specification).Where(x => x.Id == id).ToList();

            if (surveyquestion.IsNullOrAny())
            {
                surveyQuestions = surveyquestion.FirstOrDefault();
                surveyQuestions.IsDeleted = true;
                await _repositoryFactory.GetRepository<SurveyQuestions>().UpdateAsync(surveyQuestions);

                surveyQuestionsResponse = _mapper.Map<SurveyQuestions, SurveyQuestionsResponse>(surveyQuestions);
                Log.Information("Deleted SurveyQuestions response {@Response}", surveyQuestionsResponse);
            }
            else
            {
                message = DoesNotExistStr;
            }

            return true;
        }
        #region Private Methods
        private ISpecification<SurveyQuestions> GetSpecification(Expression<Func<SurveyQuestions, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<SurveyQuestions>(expression);
            specification.IncludeExp = p => p.Include(o => o.Survey);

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
        public Task<EntityResponseModel?> CreateAsync(IAuditableRequest model)
        {
            throw new NotImplementedException();
        }
        public Task<EntityResponseModel?> UpdateAsync(IAuditableRequest model)
        {
            throw new NotImplementedException();
        }
    }
}