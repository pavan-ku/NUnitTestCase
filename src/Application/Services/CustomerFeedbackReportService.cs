using AutoMapper;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.CustomerFeedbackReport;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.SurveyAnswer;
using Naava.Application.Helpers;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.Core.Entities;
using Naava.Infrastructure.Repository.Interfaces;
using Serilog;

namespace Naava.Application.Services
{
    public class CustomerFeedbackReportService : ICustomerFeedbackReportService
    {
        #region Private Readonly
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private readonly ISurveyAnswerService _surveyAnswerService;

        #endregion
        #region Consts
        private const string FeedbackReportExistStr = "Feedback Report already exists";
        private const string FeedbackReportDoesNotExistStr = "Feedback Report does not exist";


        #endregion

        #region Private Variables
        private int pageSize = 10;
        private int pageNumber = 0;
        #endregion

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="unitOfWork"></param>
        /// <param name="mapper"></param>
        public CustomerFeedbackReportService(IRepositoryFactory repositoryFactory, IMapper mapper, ISurveyAnswerService surveyAnswerService)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
            _surveyAnswerService = surveyAnswerService;

        }
        public Task<EntityResponseModel?> CreateAsync(IAuditableRequest model)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            var CurrentDate = DateTime.Now;
            List<CustomerFeedbackReportResponse> feedbackReportResponse = new List<CustomerFeedbackReportResponse>();
            var report = (List<SurveyAnswerResponse>)(await _surveyAnswerService.GetAsync(FilterConditionHelper.GetInstance().GetFilterCondition("createDate", CurrentDate.ToString()))).APIResponse.data;

            foreach (var item in report)
            {
                if (item.SurveyQuestions.QuestionType == Questiontype.StarRating && item.createdDate.Date == CurrentDate.Date)
                {
                    CustomerFeedbackReportResponse reportResponse = new CustomerFeedbackReportResponse();
                    if (item.User != null)
                    {
                        reportResponse.CustomerName = item.User?.FirstName;
                    }
                    reportResponse.Rating = item.Answer;
                    feedbackReportResponse.Add(reportResponse);
                    Log.Information("Get the CustomerFeedbackReport Response{@CustomerFeedbackReport}", feedbackReportResponse);
                }
            }


            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(feedbackReportResponse),
                Entity = null,
                EntityResponse = feedbackReportResponse
            };
            return entityResponseModel;
        }

        public Task<EntityResponseModel?> UpdateAsync(IAuditableRequest model)
        {
            throw new NotImplementedException();
        }
    }
}
