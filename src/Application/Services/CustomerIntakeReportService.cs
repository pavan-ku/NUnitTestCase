using AutoMapper;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.CustomerIntakeReport;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.IntakeAndFinance;
using Naava.Application.Helpers;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.Core.Enums;
using Naava.Infrastructure.Repository.Interfaces;

namespace Naava.Application.Services
{
    public class CustomerIntakeReportService : ICustomerIntakeReportService
    {
        #region Private Readonly
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private readonly IIntakeAndFinanceService _intakeAndFinanceService;

        #endregion
        #region Consts
        private const string AlreadyExistsStr = "Customer Intake Report already exists";
        private const string DoesNotExistStr = "Customer Intake Report does not exist";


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
        public CustomerIntakeReportService(IRepositoryFactory repositoryFactory, IMapper mapper, IIntakeAndFinanceService intakeAndFinanceService)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
            _intakeAndFinanceService = intakeAndFinanceService;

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
            var newdate = DateTime.UtcNow;
            CustomerIntakeReportResponse customerIntake = new CustomerIntakeReportResponse();

            var TotalCustomer = (List<IntakeAndFinanceResponse>)(await _intakeAndFinanceService.GetAsync(FilterConditionHelper.GetInstance().GetFilterCondition("createDate", newdate.ToString()))).APIResponse.data;

            var filteredReport = TotalCustomer.Where(user => user.createdDate.Date == newdate.Date).ToList();


            customerIntake.TotalCustomer = filteredReport.Count();

            var Email = filteredReport.Count(src => src.Channel == ChannelTypeEnum.Email);
            customerIntake.ByEmail = Email;

            var Sms = filteredReport.Count(src => src.Channel == ChannelTypeEnum.SMS);
            customerIntake.BySms = Sms;

            var Website = filteredReport.Count(src => src.Channel == ChannelTypeEnum.Website);
            customerIntake.ByWebsite = Website;

            var Refferal = filteredReport.Count(src => src.Channel == ChannelTypeEnum.Referral);
            customerIntake.ByPhysicianReferral = Refferal;

            var Call = filteredReport.Count(src => src.Channel == ChannelTypeEnum.ByCall);
            customerIntake.ByCall = Call;



            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(customerIntake),
                Entity = null,
                EntityResponse = customerIntake
            };
            return entityResponseModel;
        }

        public Task<EntityResponseModel?> UpdateAsync(IAuditableRequest model)
        {
            throw new NotImplementedException();
        }
    }
}
