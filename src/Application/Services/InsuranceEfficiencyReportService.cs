using AutoMapper;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.InsuranceBasicDetail;
using Naava.Application.DTO.InsuranceEfficiencyReport;
using Naava.Application.DTO.InsurancePlan;
using Naava.Application.Helpers;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.Infrastructure.Repository.Interfaces;
using Serilog;

namespace Naava.Application.Services
{
    public class InsuranceEfficiencyReportService : IInsuranceEfficiencyReportService
    {
        #region Private Readonly 
        private readonly IInsurancePlanService _insurancePlanService;
        private readonly IInsuranceBasicDetailService _insuranceBasicDetailService;

        #endregion
        #region Consts
        private const string AlreadyExistStr = "Insurance Efficiency Report already exists";
        private const string DoesNotExistStr = "Insurance Efficiency Report does not exist";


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
        public InsuranceEfficiencyReportService(IRepositoryFactory repositoryFactory, IMapper mapper, IInsurancePlanService insurancePlanService, IInsuranceBasicDetailService insuranceBasicDetailService)
        {
            _insurancePlanService = insurancePlanService;
            _insuranceBasicDetailService = insuranceBasicDetailService;
        }
        public Task<EntityResponseModel> CreateAsync(IAuditableRequest model)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<EntityResponseModel> GetAsync(FilterCondition? filterCondition = null)
        {
            var newdate = DateTime.Now;

            InsuranceEfficiencyReportResponse efficiencyReport = new InsuranceEfficiencyReportResponse();
            var totalEfficiencyReport = (List<InsurancePlanResponse>?)(await _insurancePlanService.GetAsync(FilterConditionHelper.GetInstance().GetFilterCondition("createDate", newdate.ToString()))).APIResponse.data;

            efficiencyReport.Total = totalEfficiencyReport.Count();

            var filterInsurance = totalEfficiencyReport.Where(user => user.createdDate.Date == newdate.Date).ToList();
            efficiencyReport.AddedToday = filterInsurance.Count();

            var insurancebasicdetails = (List<InsuranceBasicDetailResponse>?)(await _insuranceBasicDetailService.GetAsync(FilterConditionHelper.GetInstance().GetFilterCondition("createDate", newdate.ToString()))).APIResponse.data;

            if (totalEfficiencyReport.Count > 0 && insurancebasicdetails?.Count > 0)
            {
                var matchedData = totalEfficiencyReport.Where(report => insurancebasicdetails.Any(details => details.GroupNumber == report.groupCode)).ToList();
                var insuranceMatched = matchedData.Where(a => a.createdDate.Date == newdate.Date).ToList();
                efficiencyReport.Matched = insuranceMatched.Count();
                Log.Information($"Getting the efficiency Report {efficiencyReport}");
            }
            else
            {

            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(efficiencyReport),
                Entity = null,
                EntityResponse = efficiencyReport
            };
            return entityResponseModel;
        }

        public Task<EntityResponseModel> UpdateAsync(IAuditableRequest model)
        {
            throw new NotImplementedException();
        }
    }
}
