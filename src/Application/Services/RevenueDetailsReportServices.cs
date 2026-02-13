using AutoMapper;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.ReceivePayment;
using Naava.Application.DTO.RevenueReport;
using Naava.Application.Helpers;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.Infrastructure.Repository.Interfaces;
using Serilog;

namespace Naava.Application.Services
{
    public class RevenueDetailsReportServices : IRevenueDetailsReportService
    {
        #region Private Readonly
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private readonly IUserPipelineSevice _userPipelineSevice;
        private readonly IReceivePaymentService _receivePaymentService;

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
        public RevenueDetailsReportServices(IRepositoryFactory repositoryFactory, IMapper mapper, IUserPipelineSevice userPipelineSevice, IReceivePaymentService receivePaymentService)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
            _userPipelineSevice = userPipelineSevice;
            _receivePaymentService = receivePaymentService;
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
            var currentDate = DateTime.UtcNow;
            List<RevenueDetailsReportResponse> revenueReport = new List<RevenueDetailsReportResponse>();

            var paymentList = (List<ReceivedPaymentResponse>)(await _receivePaymentService.GetAsync()).APIResponse.data;
            Log.Information("List of paymentList from the RevenueDetailsReport class {@paymentList}", paymentList.FirstOrDefault());

            foreach (var payment in paymentList)
            {
                if (payment.createdDate.Date == currentDate.Date)
                {
                    RevenueDetailsReportResponse revenue = new();
                    //               revenue.ModeOfPayment = payment.PaymentMode;
                    revenue.Amount = (decimal)payment.Amount;
                    revenueReport.Add(revenue);
                }
            }
            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(revenueReport),
                Entity = null,
                EntityResponse = revenueReport
            };
            return entityResponseModel;
        }

        public Task<EntityResponseModel?> UpdateAsync(IAuditableRequest model)
        {
            throw new NotImplementedException();
        }
    }
}
