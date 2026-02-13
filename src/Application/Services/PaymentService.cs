using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.AzureFunction;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.Payment;
using Naava.Application.DTO.SuperBill;
using Naava.Application.Helpers;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.Core.Entities;
using Naava.Core.Enums;
using Naava.Infrastructure.DTO.PaymentGateway;
using Naava.Infrastructure.Helpers;
using Naava.Infrastructure.Interfaces;
using Naava.Infrastructure.Repository.Interfaces;
using Naava.Infrastructure.Specifications;
using Naava.Infrastructure.Specifications.Interfaces;
using Serilog;
using System.Linq.Expressions;
using System.Security.Claims;
using System.Text.Json;
using System.Web;

namespace Naava.Application.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private readonly IPaymentGatewayService _paymentGatewayService;
        private readonly ISuperBillService _superBillService;
        private IHttpContextAccessor _httpContextAccessor;
        public readonly IConfiguration _configuration;
        public readonly HttpClient _httpClient;
        private BaseSpecification<Payment> specification;
        private Expression<Func<Payment, bool>> expression;
        private BaseSpecification<UserTenant> userTenantSpecification;
        private Expression<Func<UserTenant, bool>> userTenantExpression;

        private const string PaymentHtmlFile = "Payment.html";
        private const string AlreadyExistsStr = "Payment  already exists";
        private const string DoesNotExistStr = "Payment  does not exist";

        private int pageSize = 10;
        private int pageNumber = 0;

        public PaymentService(IRepositoryFactory repositoryFactory, IConfiguration configuration,
            IMapper mapper, IHttpContextAccessor httpContextAccessor, HttpClient httpClient,
            IPaymentGatewayService paymentGatewayService, ISuperBillService superBillService)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
            _configuration = configuration;
            _httpClient = httpClient;
            _superBillService = superBillService;
            _paymentGatewayService = paymentGatewayService;
        }
        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            List<PaymentResponse> paymentResponses = new();
            List<Payment> payments = new();
            expression = v => v.IsDeleted != true;
            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new Payment(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<Payment>().CountAsync(expression);
            Log.Information("Payments Count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                payments = _repositoryFactory.GetRepository<Payment>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();

                if (payments != null)
                {
                    paymentResponses = _mapper.Map<List<Payment>, List<PaymentResponse>>(payments);
                    Log.Information("List of Payments Response {@paymentResponses}", paymentResponses);
                }
            }

            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(paymentResponses, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = payments,
                EntityResponse = paymentResponses
            };
        }

        public async Task<EntityResponseModel> GetSessionToken(IAuditableRequest model)
        {
            Payment? payment = new();
            PaymentInfo detailInfo = new();
            TokenRequest tokenRequest = new();
            userTenantExpression = v => v.IsDeleted != true;
            string message = "";
            string data = "";
            string token = "";
            PaymentRequest request = (PaymentRequest)model;
            Guid UserId = new Guid(_httpContextAccessor?.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value);

            Log.Information("Requesting for SessionToken");
            userTenantSpecification = new BaseSpecification<UserTenant>(userTenantExpression);
            var userTenant = _repositoryFactory.GetRepository<UserTenant>().Find(userTenantSpecification).Where(x => x.UserId == UserId).ToList();

            tokenRequest.Amount = request.Amount;

            payment.UserId = UserId;
            payment.IsActive = true;
            payment.Amount = Double.Parse(request?.Amount);
            payment.IsPartial = request.IsPartial;
            payment.PaymentStatus = PaymentStatusEnum.Pending;
            payment.PaymentMode = request.PaymentMode;
            if (request.PaymentMode == PaymentModeEnum.CreditCard)
                tokenRequest.PaymentMode = "ccsale";
            if (request.PaymentMode == PaymentModeEnum.General)
                tokenRequest.PaymentMode = "sale";
            if (request.PaymentMode == PaymentModeEnum.Electronic_Check)
                tokenRequest.PaymentMode = "ecspurchase";
            if (request.PaymentMode == PaymentModeEnum.Gift_Card)
                tokenRequest.PaymentMode = "egcsale";

            payment.PaymentDetailInfo = JsonSerializer.Serialize(detailInfo);
            payment.PaymentType = PaymentType.Income;
            var result = await CreateAsync(payment);
            payment = (Payment?)result?.Entity;
            tokenRequest.InvoiceNumber = payment?.Id.ToString() + ',' + userTenant?.FirstOrDefault()?.Id;

            {
                var response = await _paymentGatewayService.GetSessionToken(tokenRequest);

                if (response.IsSuccessStatusCode)
                {
                    List<ReceivePaymentInfo>? idArray = request.ReceivePaymentInfo;

                    foreach (var item in idArray.GetNonNullArray())
                    {
                        RPPayment rPPayment = new();
                        rPPayment.PaymentId = payment.Id;
                        rPPayment.ReceivePaymentId = item.ReceivePaymentId;
                        rPPayment.IsPartial = item.IsPartial;
                        rPPayment.Amount = item.Amount;
                        await _repositoryFactory.GetRepository<RPPayment>().AddAsync(rPPayment);
                    }

                    Expression<Func<ReceivePayment, bool>> receivePaymentExpression = v => v.IsDeleted != true;
                    BaseSpecification<ReceivePayment> receivePaymentSpecification = new BaseSpecification<ReceivePayment>(receivePaymentExpression);
                    receivePaymentSpecification.IncludeExp = p => p.Include(a => a.SuperBill);
                    var receivePayment = _repositoryFactory.GetRepository<ReceivePayment>().Find(receivePaymentSpecification).Where(rp => rp.Id == idArray[0].ReceivePaymentId).FirstOrDefault();
                    if (receivePayment?.SuperBill.IsActive == true)
                    {
                        SuperBillRequest sRequest = new();
                        _mapper.Map(receivePayment.SuperBill, sRequest);
                        sRequest.isActive = false;
                        await _superBillService.UpdateAsync(sRequest);
                    }
                    data = await response.Content.ReadAsStringAsync();
                    token = HttpUtility.UrlEncode(data);

                }
                else
                {
                    message = "Failed to reach Gateway";
                }
            }
            return
                new EntityResponseModel
                {
                    APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(token, message),
                    Entity = data,
                    EntityResponse = null
                };
        }

        public async Task<string> GatewayCancelResponse(IAuditableRequest model)
        {
            Log.Information("Payment cancelled {@model}", model);
            PaymentResponse? Response = new();
            Payment? payment = new();
            expression = v => v.IsDeleted != true;
            var Request = (CancelRequest)model;
            string[] idArray = Request.ssl_invoice_number.Split(',');
            var key = new string[] { "Id", "IsActive" };
            var value = new string[] { idArray[0], "true" };
            var userTenant = (await _repositoryFactory.GetRepository<UserTenant>().FindByIdAsync(int.Parse(idArray[1])));

            if (_httpContextAccessor.HttpContext != null)
            {
                if (string.IsNullOrEmpty(_httpContextAccessor.HttpContext.User.FindFirst("connectionString")?.Value!))
                {
                    _httpContextAccessor = await new JWTHelper(_configuration, _repositoryFactory).GetHttpContextAccessor(_httpContextAccessor, userTenant.UserId, userTenant.TenantId);
                }
            }
            var existingPayment = (List<Payment>?)(await GetAsync(FilterConditionHelper.GetInstance().GetFilterCondition(key, value))).Entity;
            payment = existingPayment?.FirstOrDefault();
            payment.PaymentStatus = PaymentStatusEnum.Cancelled;
            payment.IsActive = false;
            PaymentInfo detaiInfo = new PaymentInfo();
            detaiInfo.CancelledInfo = _mapper.Map<CancelRequest, CancelledInfo>(Request);
            payment.PaymentDetailInfo = JsonSerializer.Serialize(detaiInfo);
            var result = await _repositoryFactory.GetRepository<Payment>().UpdateAsync(payment);

            var response = ReplacePlaceholders("Cancelled");
            Log.Information("Payment updated as Cancelled {@payment}", payment);

            return response;
        }

        public async Task<string> GatewayRedirectResponse(IAuditableRequest model)
        {
            Log.Information("Payment successful {@model}", model);
            Payment? payment = new();
            var Request = (SuccessRequest)model;
            string[] idArray = Request.ssl_invoice_number.Split(',');
            var key = new string[] { "Id", "IsActive" };
            var value = new string[] { idArray[0], "true" };
            var userTenant = (await _repositoryFactory.GetRepository<UserTenant>().FindByIdAsync(int.Parse(idArray[1])));

            if (_httpContextAccessor.HttpContext != null)
            {
                if (string.IsNullOrEmpty(_httpContextAccessor.HttpContext.User.FindFirst("connectionString")?.Value!))
                {
                    _httpContextAccessor = await new JWTHelper(_configuration, _repositoryFactory).GetHttpContextAccessor(_httpContextAccessor, userTenant.UserId, userTenant.TenantId);
                }
            }
            var existingPayment = (List<Payment>?)(await GetAsync(FilterConditionHelper.GetInstance().GetFilterCondition(key, value))).Entity;
            payment = existingPayment?.FirstOrDefault();
            payment.PaymentStatus = PaymentStatusEnum.Successful;
            payment.IsActive = false;
            PaymentInfo detaiInfo = new PaymentInfo();
            detaiInfo.SuccessfulInfo = _mapper.Map<SuccessRequest, SuccessfulInfo>(Request);
            payment.PaymentDetailInfo = JsonSerializer.Serialize(detaiInfo);
            var result = await _repositoryFactory.GetRepository<Payment>().UpdateAsync(payment);
            var response = ReplacePlaceholders("Successful");
            Log.Information("Payment updated as Successful {@payment}", payment);
            return response;
        }

        public async Task<string> GatewayDeclineResponse(IAuditableRequest model)
        {
            Log.Information("Create new Payment declined {@model}", model);
            Payment? payment = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            var Request = (DeclineRequest)model;
            string[] idArray = Request.ssl_invoice_number.Split(',');
            var key = new string[] { "Id", "IsActive" };
            var value = new string[] { idArray[0], "true" };
            var userTenant = (await _repositoryFactory.GetRepository<UserTenant>().FindByIdAsync(int.Parse(idArray[1])));

            if (_httpContextAccessor.HttpContext != null)
            {
                if (string.IsNullOrEmpty(_httpContextAccessor.HttpContext.User.FindFirst("connectionString")?.Value!))
                {
                    _httpContextAccessor = await new JWTHelper(_configuration, _repositoryFactory).GetHttpContextAccessor(_httpContextAccessor, userTenant.UserId, userTenant.TenantId);
                }
            }
            var existingPayment = (List<Payment>?)(await GetAsync(FilterConditionHelper.GetInstance().GetFilterCondition(key, value))).Entity;
            payment = existingPayment?.FirstOrDefault();
            payment.PaymentStatus = PaymentStatusEnum.Declined;
            payment.IsActive = false;
            PaymentInfo detailInfo = new PaymentInfo();
            detailInfo.DeclinedInfo = _mapper.Map<DeclineRequest, DeclinedInfo>(Request);
            payment.PaymentDetailInfo = JsonSerializer.Serialize(detailInfo);
            var result = await _repositoryFactory.GetRepository<Payment>().UpdateAsync(payment);
            var response = ReplacePlaceholders("Declined");
            Log.Information("Payment updated as Declined {@payment}", payment);

            return response;
        }

        public async Task<EntityResponseModel> CheckTimeOut(IAuditableRequest model)
        {
            List<Payment> payments = new List<Payment>();
            List<PaymentResponse> paymentResponses = new List<PaymentResponse>();
            expression = v => v.IsDeleted != true;
            TenantIdRequest tenantIdRequest = (TenantIdRequest)model;
            Log.Information("Checking active payments ", tenantIdRequest.TenantId);

            if (_httpContextAccessor.HttpContext != null)
            {
                if (string.IsNullOrEmpty(_httpContextAccessor.HttpContext.User.FindFirst("connectionString")?.Value!))
                {
                    var userId = new Guid(_httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value);

                    _httpContextAccessor = await new JWTHelper(_configuration, _repositoryFactory).GetHttpContextAccessor(_httpContextAccessor, userId, tenantIdRequest.TenantId);
                }
            }

            var existingPayment = (List<Payment>?)(await GetAsync(FilterConditionHelper.GetInstance().GetFilterCondition("IsActive", "true"))).Entity;
            if (existingPayment.IsNullOrAny())
            {
                foreach (var item in existingPayment.GetNonNullArray())
                {
                    if ((DateTime.UtcNow - item.CreatedDate) > TimeSpan.FromMinutes(15))
                    {
                        item.PaymentStatus = PaymentStatusEnum.TimeOut;
                        item.IsActive = false;
                        var response = await _repositoryFactory.GetRepository<Payment>().UpdateAsync(item);
                        Log.Information("Payment updated as Timeout {@payment}", item);
                        payments.Add(item);
                    }
                }
            }
            paymentResponses = _mapper.Map<List<Payment>, List<PaymentResponse>>(payments);
            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(paymentResponses),
                Entity = payments,
                EntityResponse = null
            };
        }

        /// <summary>
        /// Creates Payment for offline payments
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public Task<EntityResponseModel?> CreateAsync(IAuditableRequest model)
        {
            throw new NotImplementedException();
        }



        #region Private Methods
        private ISpecification<Payment> GetSpecification(Expression<Func<Payment, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<Payment>(expression);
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
        public async Task<EntityResponseModel?> CreateAsync(Payment model)
        {
            Log.Information("Create new Payment {@model}", model);
            PaymentResponse? Response = new();
            Payment? payment = model;
            var message = string.Empty;
            expression = v => v.IsDeleted != true;
            specification = new BaseSpecification<Payment>(expression);

            var existingPayment = await _repositoryFactory.GetRepository<Payment>().Find(specification).Where(x => x.Id == payment.Id).CountAsync();
            if (existingPayment == 0)
            {
                await _repositoryFactory.GetRepository<Payment>().AddAsync(payment);
                Response = _mapper.Map<Payment, PaymentResponse>(payment);
                Log.Information(" Payment Created of {@Response}", Response);
            }
            else
            {
                message = AlreadyExistsStr;
            }

            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, message),
                Entity = payment,
                EntityResponse = Response
            };
        }
        public async Task<EntityResponseModel?> UpdateAsync(Payment model)
        {
            Log.Information("Update  Payment {@model}", model);
            PaymentResponse? Response = new();
            Payment? payment = new();

            var message = string.Empty;
            var existingPayment = _repositoryFactory.GetRepository<Payment>().Find(specification).Where(x => x.Id == model.Id).ToList();
            if (existingPayment.IsNullOrAny())
            {
                payment = existingPayment?.FirstOrDefault();
                _mapper.Map(model, payment);
                await _repositoryFactory.GetRepository<Payment>().UpdateAsync(payment);

                Response = _mapper.Map<Payment, PaymentResponse>(payment);
                Log.Information(" Payment Updated of {@Response}", Response);
            }
            else
            {
                message = DoesNotExistStr;
            }

            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, message),
                Entity = payment,
                EntityResponse = Response
            };
        }

        public string ReplacePlaceholders(string status)
        {
            string htmlString = "";
            var webUrl = _configuration["WebUrl"];
            Dictionary<string, object> dataDictionary = new Dictionary<string, object>
            {
                { "url", webUrl },
                { "status", status }
            };
            var filename = Path.Combine(Directory.GetCurrentDirectory(), PaymentHtmlFile);
            if (File.Exists(filename))
            {
                htmlString = File.ReadAllText(filename);

                foreach (var keyValuePair in dataDictionary)
                {

                    string placeholder = "{" + keyValuePair.Key + "}";
                    object value = keyValuePair.Value;

                    if (value != null)
                    {
                        string? replacement = value.ToString();
                        htmlString = htmlString.Replace(placeholder, replacement);
                    }
                }
            }
            return htmlString;
        }
        #endregion

        #region Not Implemented

        public Task<EntityResponseModel?> UpdateAsync(IAuditableRequest model)
        {
            throw new NotImplementedException();
        }



        public Task<bool> DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }
        #endregion
    }


}
