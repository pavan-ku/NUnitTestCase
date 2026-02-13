using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.SurveyAnswer;
using Naava.Application.DTO.User;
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
    public class SurveyAnswerService : ISurveyAnswerService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private readonly IUserService _UserService;
        private BaseSpecification<SurveyAnswer> specification;
        private Expression<Func<SurveyAnswer, bool>> expression;

        private const string AlreadyExistsStr = "SurveyAnswer  already exists";
        private const string DoesNotExistStr = "SurveyAnswer does not exist";
        private int pageSize = 10;
        private int pageNumber = 0;

        public SurveyAnswerService(IRepositoryFactory repositoryFactory,
            IMapper mapper, IUserService UserService)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
            _UserService = UserService;
        }

        public async Task<EntityResponseModel?> UpdateAsync(IAuditableRequest model)
        {
            Log.Information("Update Survey Answers {@model}", model);
            SurveyAnswerResponse? surveyAnswerResponse = new();
            SurveyAnswer? surveyAnswer = new();
            var message = string.Empty;
            expression = v => v.IsDeleted != true;
            SurveyAnswerRequest surveyAnswerRequest = (SurveyAnswerRequest)model;
            specification = new BaseSpecification<SurveyAnswer>(expression);
            var existingDetails = _repositoryFactory.GetRepository<SurveyAnswer>().Find(specification).Where(x => x.Id == surveyAnswerRequest.id).ToList();

            if (existingDetails.IsNullOrAny())
            {
                surveyAnswer = existingDetails?.FirstOrDefault();
                surveyAnswer.UserId = surveyAnswerRequest.UserId;
                surveyAnswer.QuestionId = surveyAnswerRequest.QuestionId;
                surveyAnswer.Answer = surveyAnswerRequest.Answer;

                if (await _repositoryFactory.GetRepository<SurveyAnswer>().UpdateAsync(surveyAnswer))
                {
                    surveyAnswerResponse = _mapper.Map<SurveyAnswer
                        , SurveyAnswerResponse>(surveyAnswer);
                    Log.Information("Updated SurveyAnswer Response {@Response}", surveyAnswerResponse);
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
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(surveyAnswerResponse, message),
                Entity = surveyAnswer,
                EntityResponse = surveyAnswerResponse
            };
        }

        public async Task<EntityResponseModel> CreateAsync(IAuditableRequest[] models)
        {
            Log.Information("Create new SurveyAnswer {@model}", models);
            List<SurveyAnswerResponse>? surveyAnswerResponses = new List<SurveyAnswerResponse>();
            SurveyAnswerResponse? Response = new();
            SurveyAnswer? surveyAnswer = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            foreach (var model in models)
            {
                var surveyAnswerRequest = (SurveyAnswerRequest)model;
                specification = new BaseSpecification<SurveyAnswer>(expression);
                var surveyAnswers = await _repositoryFactory.GetRepository<SurveyAnswer>().Find(specification).Where(x => x.Id == surveyAnswerRequest.id).CountAsync();
                if (surveyAnswers == 0)
                {
                    surveyAnswer = _mapper.Map<SurveyAnswerRequest, SurveyAnswer>(surveyAnswerRequest);
                    await _repositoryFactory.GetRepository<SurveyAnswer>().AddAsync(surveyAnswer);

                    Response = _mapper.Map<SurveyAnswer, SurveyAnswerResponse>(surveyAnswer);
                    Log.Information("SurveyAnswer created of {@Response}", Response);
                    surveyAnswerResponses.Add(Response);
                }
                else
                {
                    message = AlreadyExistsStr;
                }
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(surveyAnswerResponses, message),
                Entity = surveyAnswer,
                EntityResponse = surveyAnswerResponses
            };
            return entityResponseModel;
        }

        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            List<SurveyAnswerResponse> surveyAnswerResponses = new();
            List<SurveyAnswer> surveyAnswers = new();
            expression = v => v.IsDeleted != true;
            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new SurveyAnswer(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<SurveyAnswer>().CountAsync(expression);
            Log.Information("SurveyAnswer count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                surveyAnswers = _repositoryFactory.GetRepository<SurveyAnswer>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();
                Log.Information("List of surveyAnswers from SurveyAnswer {@surveyAnswers}", surveyAnswers.FirstOrDefault());

                if (surveyAnswers != null)
                {
                    surveyAnswerResponses = _mapper.Map<List<SurveyAnswer>, List<SurveyAnswerResponse>>(surveyAnswers);
                    Log.Information("List of  SurveyAnswer Responses {@surveyAnswerResponses}", surveyAnswerResponses.FirstOrDefault());

                    foreach (var res in surveyAnswerResponses)
                    {
                        var user = (List<UserResponse>?)(await _UserService.GetAsync(FilterConditionHelper.GetInstance().GetFilterCondition("id", res.UserId.ToString()))).APIResponse.data;
                        Log.Information("List of user in SurveyAnswer {@user}", user);

                        res.User = user.FirstOrDefault();
                    }
                }
            }

            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(surveyAnswerResponses, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = surveyAnswers,
                EntityResponse = surveyAnswerResponses
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            Log.Information("Delete SurveyAnswer with id {@id}", id);
            SurveyAnswerResponse? surveyAnswerResponse = new();
            SurveyAnswer? surveyAnswers = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            specification = new BaseSpecification<SurveyAnswer>(expression);
            var surveyanswer = _repositoryFactory.GetRepository<SurveyAnswer>().Find(specification).Where(x => x.Id == id).ToList();

            if (surveyanswer.IsNullOrAny())
            {
                surveyAnswers = surveyanswer?.FirstOrDefault();
                surveyAnswers.IsDeleted = true;
                await _repositoryFactory.GetRepository<SurveyAnswer>().UpdateAsync(surveyAnswers);

                surveyAnswerResponse = _mapper.Map<SurveyAnswer, SurveyAnswerResponse>(surveyAnswers);
                Log.Information("Deleted SurveyAnswer Response {@Response}", surveyAnswerResponse);

            }
            else
            {
                message = DoesNotExistStr;
            }
            return true;
        }

        #region Private Methods
        private ISpecification<SurveyAnswer> GetSpecification(Expression<Func<SurveyAnswer, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<SurveyAnswer>(expression);
            specification.IncludeExp = p => p.Include(o => o.SurveyQuestions).ThenInclude(o => o.Survey);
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
    }
}
