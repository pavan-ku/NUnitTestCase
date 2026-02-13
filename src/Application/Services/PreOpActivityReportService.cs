using AutoMapper;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.PreOpActivityReport;
using Naava.Application.DTO.PreOpbyInsuranceandCareplan;
using Naava.Application.Helpers;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.Infrastructure.Repository.Interfaces;
using Serilog;

namespace Naava.Application.Services
{
    public class PreOpActivityReportService : IPreOpActivityReportService
    {
        #region Private Readonly
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private readonly IPreOpbyInsuranceandCareplanService _preOpbyInsuranceandCareplanService;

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
        public PreOpActivityReportService(IRepositoryFactory repositoryFactory, IMapper mapper, IPreOpbyInsuranceandCareplanService preOpbyInsuranceandCareplanService)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
            _preOpbyInsuranceandCareplanService = preOpbyInsuranceandCareplanService;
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
            var currentDate = DateTime.UtcNow;
            PreOpActivityReportResponse ActivityReport = new PreOpActivityReportResponse();
            var preop = (List<PreOpbyInsuranceandCareplanResponse>)(await _preOpbyInsuranceandCareplanService.GetAsync()).APIResponse.data;

            ActivityReport.Open = preop.Where(d => d.isCompleted == false && d.DueDate >= currentDate).Count();
            Log.Information("Check the ActivityReport open Count  {@Count}", ActivityReport.Open);

            ActivityReport.Delayed = preop.Where(d => d.isCompleted == false && d.DueDate <= currentDate).Count();
            Log.Information("Check the ActivityReport Delayed Count  {@Count}", ActivityReport.Delayed);
            Log.Information("Get the all Reponses of the ActivityReport {@Response}", ActivityReport);

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(ActivityReport),
                Entity = null,
                EntityResponse = ActivityReport
            };
            return entityResponseModel;
        }

        public Task<EntityResponseModel?> UpdateAsync(IAuditableRequest model)
        {
            throw new NotImplementedException();
        }


    }
}
