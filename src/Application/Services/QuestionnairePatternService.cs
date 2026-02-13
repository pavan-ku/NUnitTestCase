using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.QuestionnairePattern;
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
    public class QuestionnairePatternService : IQuestionnairePatternService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private BaseSpecification<QuestionnairePattern> specification;
        private Expression<Func<QuestionnairePattern, bool>> expression;
        private const string AlreadyExistsStr = "QuestionnairePattern already exists";
        private const string DoesNotExistStr = "QuestionnairePattern does not exist";

        private int pageSize = 10;
        private int pageNumber = 0;

        public QuestionnairePatternService(IRepositoryFactory repositoryFactory,
             IMapper mapper)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
        }

        private ISpecification<QuestionnairePattern> GetSpecification(Expression<Func<QuestionnairePattern, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<QuestionnairePattern>(expression);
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
            Log.Information("Create new QuestionnairePattern {@model}", model);
            QuestionnairePatternResponse? Response = new();
            expression = v => v.IsDeleted != true;
            QuestionnairePattern? questionnaire = new();
            specification = new BaseSpecification<QuestionnairePattern>(expression);
            var message = string.Empty;
            var Request = (QuestionnairePatternRequest)model;
            specification = new BaseSpecification<QuestionnairePattern>(expression);
            var existingDetails = await _repositoryFactory.GetRepository<QuestionnairePattern>().Find(specification).Where(x => x.Id == Request.id).CountAsync();
            if (existingDetails == 0)
            {
                questionnaire = _mapper.Map<QuestionnairePatternRequest, QuestionnairePattern>(Request);
                await _repositoryFactory.GetRepository<QuestionnairePattern>().AddAsync(questionnaire);

                Response = _mapper.Map<QuestionnairePattern, QuestionnairePatternResponse>(questionnaire);
                Log.Information("QuestionnairePattern created of {@Response}", Response);
            }
            else
            {
                message = AlreadyExistsStr;
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, message),
                Entity = questionnaire,
                EntityResponse = Response
            };
            return entityResponseModel;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            Log.Information("Deleting current QuestionnairePattern {@id}", id);
            QuestionnairePatternResponse? Response = new();
            expression = v => v.IsDeleted != true;
            QuestionnairePattern? questionnaire = new();
            var message = string.Empty;
            specification = new BaseSpecification<QuestionnairePattern>(expression);
            var existingDetails = _repositoryFactory.GetRepository<QuestionnairePattern>().Find(specification).Where(x => x.Id == id).ToList();

            if (existingDetails.IsNullOrAny())
            {
                questionnaire = existingDetails?.FirstOrDefault();
                questionnaire.IsDeleted = true;
                await _repositoryFactory.GetRepository<QuestionnairePattern>().UpdateAsync(questionnaire);

                Response = _mapper.Map<QuestionnairePattern, QuestionnairePatternResponse>(questionnaire);
                Log.Information(" {@Response} QuestionnairePattern deleted ", Response);
            }
            else
            {
                message = DoesNotExistStr;
            }
            return true;
        }

        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            List<QuestionnairePatternResponse> Response = new();
            expression = v => v.IsDeleted != true;
            List<QuestionnairePattern> questionnaire = new();
            expression = v => v.IsDeleted != true;
            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new QuestionnairePattern(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<QuestionnairePattern>().CountAsync(expression);
            Log.Information("QuestionnairePattern count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                questionnaire = _repositoryFactory.GetRepository<QuestionnairePattern>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();
                Log.Information("List of QuestionnairePattern {@questionnaire}", questionnaire.FirstOrDefault());


                if (questionnaire != null)
                {
                    Response = _mapper.Map<List<QuestionnairePattern>, List<QuestionnairePatternResponse>>(questionnaire);
                    Log.Information("List of QuestionnairePatterns Response {@Response}", Response.FirstOrDefault());
                }
            }
            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = questionnaire,
                EntityResponse = Response
            };
        }

        public async Task<EntityResponseModel?> UpdateAsync(IAuditableRequest model)
        {
            Log.Information("Update  QuestionnairePattern {@model}", model);
            QuestionnairePatternResponse? Response = new();
            expression = v => v.IsDeleted != true;
            QuestionnairePattern? questionnaire = new();
            var message = string.Empty;
            QuestionnairePatternRequest Request = (QuestionnairePatternRequest)model;
            specification = new BaseSpecification<QuestionnairePattern>(expression);
            var existingDetails = _repositoryFactory.GetRepository<QuestionnairePattern>().Find(specification).Where(x => x.Id == Request.id).ToList();
            if (existingDetails.IsNullOrAny())
            {
                questionnaire = existingDetails?.FirstOrDefault();
                if (await _repositoryFactory.GetRepository<QuestionnairePattern>().UpdateAsync(questionnaire))
                {
                    Response = _mapper.Map<QuestionnairePattern, QuestionnairePatternResponse>(questionnaire);
                    Log.Information("Updated QuestionnairePattern Response {@Response}", Response);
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
                Entity = questionnaire,
                EntityResponse = Response
            };
        }
    }
}
