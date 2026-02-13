using AutoMapper;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.Pipeline;
using Naava.Application.DTO.UserPipeline;
using Naava.Application.Helpers;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.Infrastructure.Repository.Interfaces;
using Serilog;

namespace Naava.Application.Services
{
    public class PipelineReportService : IPipelineReportService
    {
        #region Private Readonly
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;

        private readonly IUserPipelineSevice _userPipelineSevice;
        private readonly IPipelineService _pipelineService;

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
        public PipelineReportService(IRepositoryFactory repositoryFactory, IMapper mapper, IUserPipelineSevice userPipelineSevice, IPipelineService pipelineService)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;

            _userPipelineSevice = userPipelineSevice;
            _pipelineService = pipelineService;
        }
        public Task<EntityResponseModel> CreateAsync(IAuditableRequest model)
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
            var pipelineList = (List<UserPipelineResponse>)(await _userPipelineSevice.GetAsync(FilterConditionHelper.GetInstance().GetFilterCondition("createDate", CurrentDate.ToString()))).APIResponse.data;

            var pipelinecount = new Dictionary<string, int>();
            var pipeline = (List<PipelineResponse>)(await _pipelineService.GetAsync()).APIResponse.data;

            foreach (var p in pipeline)
            {
                var count = pipelineList.Count(u => u.PipelineId == p.id && u.createdDate.Date == CurrentDate.Date);
                pipelinecount.Add(p.PipelineTitle, count);
                Log.Information("Pipeline Count {@Count}", count);
                Log.Information("Pipeline Count response {@Count}", pipelinecount);
            }
            pipelinecount.Add("TotalPatient", pipelineList.Count);


            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(pipelinecount),
                Entity = null,
                EntityResponse = pipelinecount
            };
            return entityResponseModel;

        }

        public Task<EntityResponseModel?> UpdateAsync(IAuditableRequest model)
        {
            throw new NotImplementedException();
        }
    }
}
