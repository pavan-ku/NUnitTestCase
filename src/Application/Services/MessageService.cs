//using AutoMapper;
//using Microsoft.AspNetCore.Http;
//using Microsoft.Extensions.Logging;
//using Naava.Application.DTO.Auditable;
//using Naava.Application.DTO.EntityResponse;
//using Naava.Application.DTO.Message;
//using Naava.Application.DTO.Survey;
//using Naava.Application.Helpers;
//using Naava.Application.Interfaces;
//using Naava.Common;
//using Naava.Core.Entities;
//using Naava.Infrastructure.Repository.Interfaces;
//using Naava.Infrastructure.Specifications;
//using Naava.Infrastructure.Specifications.Interfaces;
//using Naava.Infrastructure.UnitOfWork.Interfaces;
//using System.Linq.Expressions;
//using System.Security.Claims;

//namespace Naava.Application.Services
//{
//    public class MessageService : IMessageService
//    {
//        private readonly IUnitOfWork _unitOfWork;
//        private readonly IMapper _mapper;
//        private readonly IRepository<Message> repository;
//        private readonly ILogger<Message> ;
//        private readonly IHttpContextAccessor _httpContextAccessor;
//        private readonly ITenantService _tenantService;
//        private const string surveyAlreadyExistsStr = "Message  already exists";
//        private const string surveyDoesNotExistStr = "Message does not exist";
//        
//        private Tenant tenant;
//        private int pageSize = 10;
//        private int pageNumber = 0;

//        public MessageService(IUnitOfWork unitOfWork,
//            IMapper mapper,
//            ILogger<Message> logger, IHttpContextAccessor httpContextAccessor, ITenantService tenantService)
//        {
//            _unitOfWork = unitOfWork;
//            _mapper = mapper;
//           
//            _httpContextAccessor = httpContextAccessor;
//            _tenantService = tenantService;
//            SetTenant().Wait();
//            repository = _unitOfWork.GenericRepository<Message>(ContextType.Business, tenant);

//        }

//        private async Task SetTenant()
//        {
//            var userId = _httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

//            if (userId != null)
//            {
//                var tenantValue = await _tenantService.GetTenantByUserId();
//                tenant = tenantValue;
//            }
//        }

//        public async Task<EntityResponseModel> UpdateAsync(IAuditableRequest model)
//        {
//            .LogDebug("Update Message{@model}", model);
//            //SurveyResponse surveyResponse = null;
//            //Message survey = null;
//            //var message = string.Empty;
//            //SurveyRequest surveyRequest = (SurveyRequest)model;

//            //var existingDevice = (List<Survey>)(await GetAsync(FilterConditionHelper.GetInstance().GetFilterCondition(idStr, surveyRequest.id.ToString()))).Entity;

//            //if (existingDevice.Any())
//            //{
//            //    survey = existingDevice.FirstOrDefault();
//            //    survey.Name = surveyRequest.Name;
//            //    survey.ShortName = surveyRequest.ShortName;
//            //    survey.Description = surveyRequest.Description;
//            //    survey.Link = surveyRequest.Link;
//            //    survey.TriggerAfter = surveyRequest.TriggerAfter;
//            //    await repository.UpdateAsync(survey);
//            //    await _unitOfWork.SaveAsync();
//            //    surveyResponse = _mapper.Map<Survey
//            //        , SurveyResponse>(survey);

//            //}
//            //else
//            //{
//            //    message = surveyDoesNotExistStr;
//            //}


//            return new EntityResponseModel
//            {
//                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(null),
//                Entity = null,
//                EntityResponse = null
//            };
//        }

//        public async Task<EntityResponseModel> CreateAsync(IAuditableRequest model)
//        {
//            .LogDebug("Create New Message{@model}", model);

//            MessageResponse? messageResponse = null;
//            Message msg = null;
//            var message = string.Empty;
//            var surveyRequest = (MessageRequest)model;
//            var existingDevice = (List<Message>)(await GetAsync(FilterConditionHelper.GetInstance().GetFilterCondition(idStr, surveyRequest.id.ToString()))).Entity;
//            if (!existingDevice.Any())
//            {
//                msg = _mapper.Map<MessageRequest, Message>(surveyRequest);
//                await repository.AddAsync(msg);
//                await _unitOfWork.SaveAsync();
//                messageResponse = _mapper.Map<Message, MessageResponse>(msg);

//            }
//            else
//            {
//                message = surveyAlreadyExistsStr;
//            }

//            var entityResponseModel = new EntityResponseModel
//            {
//                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(messageResponse, message),
//                Entity = msg,
//                EntityResponse = messageResponse
//            };
//            return entityResponseModel;
//        }

//        public async Task<EntityResponseModel> GetAsync(FilterCondition? filterCondition = null)
//        {

//            List<MessageResponse> messageResponses = new();
//            List<Message> msgs = new();
//            Expression<Func<Message, bool>> expression = v => v.IsDeleted != true;
//            var sortField = "none";
//            var sortOrder = 1;
//            if (filterCondition != null)
//            {
//                sortField = filterCondition.SortField;
//                sortOrder = filterCondition.SortOrder;
//                pageNumber = filterCondition.PageNumber;
//                pageSize = filterCondition.PageSize;

//                expression = expression.GetExpressionFromProperties(new Message(), filterCondition);
//            }
//            int count = await repository.CountAsync(expression);
//            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
//            if (count != 0)
//            {
//                msgs = (await repository.Find(GetSpecification(expression, sortField, sortOrder))).ToList();

//                if (msgs != null)
//                {
//                    messageResponses = _mapper.Map<List<Message>, List<MessageResponse>>(msgs);
//                }
//            }



//            return new EntityResponseModel
//            {
//                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(messageResponses, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
//                Entity = msgs,
//                EntityResponse = messageResponses
//            };
//        }

//        public async Task<bool> DeleteAsync(int id)
//        {
//            .LogDebug("Delete Message{@id}", id);

//            MessageResponse surveyResponse = null;
//            Message survey = new();
//            var message = string.Empty;
//            var existingDevice = (List<Message>)(await GetAsync(FilterConditionHelper.GetInstance().GetFilterCondition(idStr, id.ToString()))).Entity;

//            if (existingDevice.Any())
//            {
//                survey = existingDevice.FirstOrDefault();
//                survey.IsDeleted = true;
//                await repository.UpdateAsync(survey);
//                await _unitOfWork.SaveAsync();
//                surveyResponse = _mapper.Map<Message, MessageResponse>(survey);

//            }
//            else
//            {
//                message = surveyDoesNotExistStr;
//            }


//            return true;
//        }
//        #region Private Methods
//        private ISpecification<Message> GetSpecification(Expression<Func<Message, bool>> expression = null, string sortField = "none", int sortOrder = -1)

//        {

//            if (expression == null)
//                expression = v => v.IsDeleted != true;
//            BaseSpecification<Message> specification =
//                                                                new BaseSpecification<Message>(expression);

//            //specification.IncludeExp = p => p.Include(o => o.EmployeeRoles);
//            if (sortField != "none" && !string.IsNullOrEmpty(sortField))
//                specification.OrderByDescending = p => p.GetSortOrder(sortField, sortOrder);
//            else
//                specification.OrderByDescending = p => p.OrderByDescending(p => p.IsDeleted)
//                                                   .ThenByDescending(p => p.CreatedDate)
//                                                   .ThenByDescending(p => p.Id);
//            specification.IsPagingEnabled = true;
//            specification.Skip = (pageNumber) * pageSize;
//            specification.Take = pageSize;

//            return specification;
//        }

//        #endregion

//    }
//}
