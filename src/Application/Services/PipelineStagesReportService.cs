using AutoMapper;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.PipelineStagesReport;
using Naava.Application.DTO.UserPipeline;
using Naava.Application.Helpers;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.Core.Enums;
using Naava.Infrastructure.Repository.Interfaces;
using Serilog;

namespace Naava.Application.Services
{
    public class PipelineStagesReportService : IPipelineStagesReportService
    {
        #region Private Readonly
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private readonly IUserPipelineSevice _userPipelineSevice;

        #endregion
        #region Consts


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
        public PipelineStagesReportService(IRepositoryFactory repositoryFactory, IMapper mapper, IUserPipelineSevice userPipelineSevice)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
            _userPipelineSevice = userPipelineSevice;
        }
        public Task<EntityResponseModel?> CreateAsync(IAuditableRequest model)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }
        public record dateRange(int minDate, int maxDate);
        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            var newDate = DateTime.Now;
            List<PipelineStagesReportResponse> stagesReportResponse = new List<PipelineStagesReportResponse>();
            var pipelinestages = (List<UserPipelineResponse>)(await _userPipelineSevice.GetAsync(FilterConditionHelper.GetInstance().GetFilterCondition("createDate", newDate.ToString()))).APIResponse.data;

            var pipstage = pipelinestages.SelectMany(a => a.StageStatuses).ToList();
            int[] StagesCnt = new int[] { 0, 0, 0, 0, 0, 0, 0, 0 };
            List<dateRange> dateRangeList = new List<dateRange>()
            {
                new dateRange(0,3),
                new dateRange(4,5),
                new dateRange(6,10),
                new dateRange(11,int.MaxValue)

            };
            foreach (var item in dateRangeList)
            {
                for (int i = 0; i < 8; i++)
                {
                    StagesCnt[i] = pipstage.Count(x => x.StageId == (i + 1) && x.Status == StageStatusEnum.Started && (newDate - x.CreatedDate).Days >= item.minDate && (newDate - x.CreatedDate).Days <= item.maxDate);
                }

                PipelineStagesReportResponse stages = new PipelineStagesReportResponse();
                stages.StageGrading = item.ToString();
                stages.AcquireCustomer = StagesCnt[0];
                stages.EducateCustomer = StagesCnt[1];
                stages.RegisterCustomer = StagesCnt[2];
                stages.CheckAffordiability = StagesCnt[3];
                stages.PlanMedicalServices = StagesCnt[4];
                stages.PreparePatient = StagesCnt[5];
                stages.ProvideCare = StagesCnt[6];
                stages.ProvideAfterCare = StagesCnt[7];
                stagesReportResponse.Add(stages);
                Log.Information(" List of Pipeline Stages Report Response  {@Response}", stagesReportResponse);
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(stagesReportResponse),
                Entity = null,
                EntityResponse = stagesReportResponse
            };
            return entityResponseModel;
        }

        public Task<EntityResponseModel?> UpdateAsync(IAuditableRequest model)
        {
            throw new NotImplementedException();
        }
    }
}
