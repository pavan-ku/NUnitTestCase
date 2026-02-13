using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.SendPostCareSurvey;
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
    public class SendPostCareSurveyService : ISendPostCareSurveyService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private readonly IUserService _UserService;
        private BaseSpecification<SendPostCareSurvey> specification;
        private Expression<Func<SendPostCareSurvey, bool>> expression;

        private const string AlreadyExistsStr = "SendPostCareSurvey already exists";
        private const string doesNotExistStr = "SendPostCareSurvey does not exist";

        private int pageSize = 10;
        private int pageNumber = 0;

        public SendPostCareSurveyService(IRepositoryFactory repositoryFactory,
            IMapper mapper, IUserService UserService)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
            _UserService = UserService;
        }

        public async Task<EntityResponseModel?> UpdateAsync(IAuditableRequest model)
        {
            Log.Information("Update Send Post CareSurvey {@model}", model);
            SendPostCareSurveyResponse response = new();
            SendPostCareSurvey sendPostCare = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            SendPostCareSurveyRequest request = (SendPostCareSurveyRequest)model;
            specification = new BaseSpecification<SendPostCareSurvey>(expression);
            var existingDetails = _repositoryFactory.GetRepository<SendPostCareSurvey>().Find(specification).Where(x => x.Id == request.id).ToList();

            if (existingDetails.IsNullOrAny())
            {
                sendPostCare = existingDetails?.FirstOrDefault();
                _mapper.Map(request, sendPostCare);
                if (await _repositoryFactory.GetRepository<SendPostCareSurvey>().UpdateAsync(sendPostCare))
                {
                    response = _mapper.Map<SendPostCareSurvey, SendPostCareSurveyResponse>(sendPostCare);
                    Log.Information("Updated SendPostCareSurvey response {@response}", response);
                }
                else
                {
                    //Failed to Update
                    message = "Failed to Update";
                };
            }
            else
            {
                message = doesNotExistStr;
            }

            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(response, message),
                Entity = sendPostCare,
                EntityResponse = response
            };
        }

        public async Task<EntityResponseModel> CreateAsync(IAuditableRequest model)
        {
            Log.Information("Create SendPostCareSurvey {@model}", model);

            SendPostCareSurveyResponse? response = new();
            SendPostCareSurvey sendPostCareSurvey = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            var request = (SendPostCareSurveyRequest)model;
            specification = new BaseSpecification<SendPostCareSurvey>(expression);
            var existingDetails = await _repositoryFactory.GetRepository<SendPostCareSurvey>().Find(specification).Where(x => x.Id == request.id).CountAsync();
            if (existingDetails == 0)
            {
                sendPostCareSurvey = _mapper.Map<SendPostCareSurveyRequest, SendPostCareSurvey>(request);
                await _repositoryFactory.GetRepository<SendPostCareSurvey>().AddAsync(sendPostCareSurvey);

                response = _mapper.Map<SendPostCareSurvey, SendPostCareSurveyResponse>(sendPostCareSurvey);
                Log.Information("SendPostCareSurvey created of {@response}", response);
            }
            else
            {
                message = AlreadyExistsStr;
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(response, message),
                Entity = sendPostCareSurvey,
                EntityResponse = response
            };
            return entityResponseModel;
        }

        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            List<SendPostCareSurveyResponse> responses = new();
            List<SendPostCareSurvey> sendPostCareSurveys = new();
            expression = v => v.IsDeleted != true;
            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new SendPostCareSurvey(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<SendPostCareSurvey>().CountAsync(expression);
            Log.Information("SendPostCareSurvey count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                sendPostCareSurveys = _repositoryFactory.GetRepository<SendPostCareSurvey>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();
                Log.Information("List of sendPostCareSurveys form SendPostCareSurvey {@Response}", sendPostCareSurveys.FirstOrDefault());

                if (sendPostCareSurveys != null)
                {
                    responses = _mapper.Map<List<SendPostCareSurvey>, List<SendPostCareSurveyResponse>>(sendPostCareSurveys);
                    Log.Information("List of SendPostCareSurvey responses {@responses}", responses.FirstOrDefault());
                    foreach (var response in responses)
                    {
                        var userList = (List<UserResponse>)(await _UserService.GetAsync(FilterConditionHelper.GetInstance().GetFilterCondition("id", response.UserId.ToString()))).APIResponse.data;
                        response.User = userList.FirstOrDefault();
                    }
                }
            }

            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(responses, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = sendPostCareSurveys,
                EntityResponse = responses
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            Log.Information("Delete SendPostCareSurvey with id {@id}", id);
            SendPostCareSurveyResponse surveyResponse = null;
            SendPostCareSurvey survey = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            specification = new BaseSpecification<SendPostCareSurvey>(expression);
            var existingDetails = _repositoryFactory.GetRepository<SendPostCareSurvey>().Find(specification).Where(x => x.Id == id).ToList();

            if (existingDetails.IsNullOrAny())
            {
                survey = existingDetails?.FirstOrDefault();
                survey.IsDeleted = true;
                await _repositoryFactory.GetRepository<SendPostCareSurvey>().UpdateAsync(survey);

                surveyResponse = _mapper.Map<SendPostCareSurvey, SendPostCareSurveyResponse>(survey);
                Log.Information("Deleted SendPostCareSurvey Response {@surveyResponse}", surveyResponse);
            }
            else
            {
                message = doesNotExistStr;
            }
            return true;
        }
        #region Private Methods
        private ISpecification<SendPostCareSurvey> GetSpecification(Expression<Func<SendPostCareSurvey, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<SendPostCareSurvey>(expression);
            // specification.IncludeExp = p => p.Include(o => o.Address);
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
