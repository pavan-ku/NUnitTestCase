using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.PredefinedQuestionnaire;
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
    public class PredefinedQuestionnaireService : IPredefinedQuestionnaireService
    {
        private readonly IMapper _mapper;
        private readonly IRepositoryFactory _repositoryFactory;
        private BaseSpecification<PredefinedQuestionnaire> specification;
        private Expression<Func<PredefinedQuestionnaire, bool>> expression;

        private const string AlreadyExistsStr = "Questionnaire already exists";
        private const string DoesNotExistStr = "Questionnaire does not exist";

        private int pageSize = 10;
        private int pageNumber = 0;

        public PredefinedQuestionnaireService(IRepositoryFactory repositoryFactory,
            IMapper mapper)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;


        }
        public async Task<EntityResponseModel?> CreateAsync(IAuditableRequest model)
        {
            Log.Information("Create New predefined Questionnaire{@model}", model);
            PredefinedQuestionnaireResponse? Response = new();
            expression = v => v.IsDeleted != true;
            PredefinedQuestionnaire? predefined = new();
            specification = new BaseSpecification<PredefinedQuestionnaire>(expression);
            var message = string.Empty;
            var Request = (PredefinedQuesnnaireRequest)model;
            var existingpreques = await _repositoryFactory.GetRepository<PredefinedQuestionnaire>().Find(specification).Where(x => x.Id == Request.id).CountAsync();
            if (existingpreques == 0)
            {
                predefined = _mapper.Map<PredefinedQuesnnaireRequest, PredefinedQuestionnaire>(Request);
                await _repositoryFactory.GetRepository<PredefinedQuestionnaire>().AddAsync(predefined);
                Response = _mapper.Map<PredefinedQuestionnaire, PredefinedQuestionnaireResponse>(predefined);
                Log.Information("Predefined Questionnaire Created of {@Response}", Response);
            }
            else
            {
                message = AlreadyExistsStr;
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, message),
                Entity = predefined,
                EntityResponse = Response
            };
            return entityResponseModel;
        }
        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            List<PredefinedQuestionnaireResponse> Responses = new();
            expression = v => v.IsDeleted != true;
            List<PredefinedQuestionnaire> predefined = new();

            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new PredefinedQuestionnaire(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<PredefinedQuestionnaire>().CountAsync(expression);
            Log.Information(" PredefinedQuestionnaire Count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                predefined = _repositoryFactory.GetRepository<PredefinedQuestionnaire>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();

                if (predefined != null)
                {
                    Responses = _mapper.Map<List<PredefinedQuestionnaire>, List<PredefinedQuestionnaireResponse>>(predefined);
                    Log.Information(" List of PredefinedQuestionnaire Responses {@Responses}", Responses);

                }
            }

            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Responses, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = predefined,
                EntityResponse = Responses
            };
        }
        private ISpecification<PredefinedQuestionnaire> GetSpecification(Expression<Func<PredefinedQuestionnaire, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<PredefinedQuestionnaire>(expression);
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
        #region NOTIMPLEMENTED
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
