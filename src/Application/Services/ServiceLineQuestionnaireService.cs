using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.PatientLeadStatus;
using Naava.Application.DTO.ServiceLineQuestionnaire;
using Naava.Application.Helpers;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.Core.Entities;
using Naava.Core.Enums;
using Naava.Infrastructure.Repository.Interfaces;
using Naava.Infrastructure.Specifications;
using Naava.Infrastructure.Specifications.Interfaces;
using Serilog;
using System.Linq.Expressions;
using System.Text.Json;

namespace Naava.Application.Services
{
    public class ServiceLineQuestionnaireService : IServiceLineQuestionnaireService
    {
        private readonly IMapper _mapper;
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IPatientLeadStatusService _statusService;
        private BaseSpecification<ServiceLineQuestionnaire> specification;
        private Expression<Func<ServiceLineQuestionnaire, bool>> expression;
        private BaseSpecification<User> userSpecification;
        private Expression<Func<User, bool>> userExpression;
        private const string AlreadyExistsStr = "QuestionnairePattern already exists";
        private const string DoesNotExistStr = "QuestionnairePattern does not exist";
        private Tenant tenant;
        private int pageSize = 10;
        private int pageNumber = 0;
        public ServiceLineQuestionnaireService(IRepositoryFactory repositoryFactory, IMapper mapper,
              IPatientLeadStatusService statusService)
        {
            _mapper = mapper;
            _statusService = statusService;
            _repositoryFactory = repositoryFactory;
            userExpression = v => v.IsDeleted != true;
            userSpecification = new BaseSpecification<User>(userExpression);
        }
        private ISpecification<ServiceLineQuestionnaire> GetSpecification(Expression<Func<ServiceLineQuestionnaire, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<ServiceLineQuestionnaire>(expression);
            if (expression == null)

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
        public async Task<EntityResponseModel> CreateAsync(IAuditableRequest model)
        {
            Log.Information("Create new ServiceLineQuestionnaire {@model}", model);
            ServiceLineQuestionnaireResponse? Response = new();
            ServiceLineQuestionnaire? questionnaire = new();
            PatientLeadStatusRequest statusRequest = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            var Request = (ServiceLineQuestionRequest)model;
            var userExist = _repositoryFactory.GetRepository<User>().Find(userSpecification).Where(x => x.Email == Request.EmailId).FirstOrDefault();
            specification = new BaseSpecification<ServiceLineQuestionnaire>(expression);
            var existingsQuestionnaire = await _repositoryFactory.GetRepository<ServiceLineQuestionnaire>().Find(specification).Where(x => x.UserId == userExist.Id).CountAsync();
            if (userExist != null)
            {
                questionnaire.IsActive = true;
                questionnaire.Questionnaire = JsonSerializer.Serialize(Request.Questionnaire);
                questionnaire.UserId = userExist.Id;
                await _repositoryFactory.GetRepository<ServiceLineQuestionnaire>().AddAsync(questionnaire);
                Response = _mapper.Map<ServiceLineQuestionnaire, ServiceLineQuestionnaireResponse>(questionnaire);
                Response.UserId = userExist.Id;
                Log.Information("ServiceLineQuestionnaire created of  {@response}", Response);

                var isBoost = Response.Questionnaire.Where(a => a.isBoost).ToList();
                double boostQuestioncount = isBoost.Count();

                var ansCount = (
                   from boost in isBoost
                   from ans in boost.BoostAnswers
                   where boost.UserAnswer.Any(x => x.Value.Contains(ans))
                   select ans).Count();

                double percentage = (ansCount / boostQuestioncount) * 100;
                statusRequest.Status = percentage >= 60 ? PatientLeadStatusEnum.Hot : (percentage >= 40 ? PatientLeadStatusEnum.Warm : PatientLeadStatusEnum.Cold); statusRequest.UserId = questionnaire.UserId;
                statusRequest.isActive = true;
                var result = _statusService.UpsertAsync(statusRequest);
                Log.Information("Updating Lead status based on answers from serviceline questionnaire");

            }
            else
            {
                message = "User Not Exist or Give Valid Email";
            }


            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, message),
                Entity = questionnaire,
                EntityResponse = Response
            };
            return entityResponseModel;
        }
        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            List<ServiceLineQuestionnaireResponse> Response = new();
            List<ServiceLineQuestionnaire> questionnaire = new();
            expression = v => v.IsDeleted != true;

            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new ServiceLineQuestionnaire(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<ServiceLineQuestionnaire>().CountAsync(expression);
            Log.Information(" ServiceLineQuestionnaire count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                questionnaire = _repositoryFactory.GetRepository<ServiceLineQuestionnaire>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();
                Log.Information(" List of questionnaire from ServiceLineQuestionnaire {@questionnaire}", questionnaire);
                if (questionnaire != null)
                {
                    Response = _mapper.Map<List<ServiceLineQuestionnaire>, List<ServiceLineQuestionnaireResponse>>(questionnaire);
                    Log.Information(" List of ServiceLineQuestionnaire Response {@Response}", Response);
                }
            }
            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = questionnaire,
                EntityResponse = Response
            };

        }
        public async Task<EntityResponseModel> UpdateAsync(IAuditableRequest model)
        {
            Log.Information("Update current Questionnaire {@model}", model);
            ServiceLineQuestionnaireResponse? Response = new();
            ServiceLineQuestionnaire? questionnaire = new();
            var message = string.Empty;
            ServiceLineQuestionRequest Request = (ServiceLineQuestionRequest)model;
            var existingsquestionnaire = _repositoryFactory.GetRepository<ServiceLineQuestionnaire>().Find(specification).Where(x => x.Id == Request.id).ToList();
            if (existingsquestionnaire.IsNullOrAny())
            {
                questionnaire = _mapper.Map<ServiceLineQuestionRequest, ServiceLineQuestionnaire>(Request);

                if (await _repositoryFactory.GetRepository<ServiceLineQuestionnaire>().UpdateAsync(questionnaire))
                {
                    Response = _mapper.Map<ServiceLineQuestionnaire, ServiceLineQuestionnaireResponse>(questionnaire);
                    Log.Information("Updated Job Response {@Response}", Response);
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
        #region NOTIMPLEMENTED
        public Task<bool> DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }
        #endregion

    }
}