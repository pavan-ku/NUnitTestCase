using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Naava.Core.Entities;
using Naava.Infrastructure.DTO.PaymentGateway;
using Naava.Infrastructure.Interfaces;
using Naava.Infrastructure.Repository.Interfaces;
using Naava.Infrastructure.Specifications;
using System.Linq.Expressions;
using System.Text.Json;

namespace Naava.Infrastructure.Services
{
    public class PaymentGatewayService : IPaymentGatewayService
    {
        public readonly IConfiguration _configuration;
        public readonly HttpClient _httpClient;
        private readonly IRepositoryFactory _repositoryFactory;
        private IHttpContextAccessor _httpContextAccessor;
        private Expression<Func<TenantPaymentNEmailDetails, bool>> expression;
        private BaseSpecification<TenantPaymentNEmailDetails> specification;

        public PaymentGatewayService(IConfiguration configuration, HttpClient httpClient,
            IRepositoryFactory repositoryFactory, IHttpContextAccessor httpContextAccessor)
        {
            _configuration = configuration;
            _httpClient = httpClient;
            _repositoryFactory = repositoryFactory;
            _httpContextAccessor = httpContextAccessor;
            expression = v => v.IsDeleted != true;
            specification = new BaseSpecification<TenantPaymentNEmailDetails>(expression);
        }
        public async Task<HttpResponseMessage> GetSessionToken(TokenRequest tokenRequest)
        {

            var tenantId = new Guid(_httpContextAccessor.HttpContext.User.FindFirst("tenantId")?.Value!);
            var data = _repositoryFactory.GetRepository<TenantPaymentNEmailDetails>().Find(specification)
                              .Where(a => a.TenantId == tenantId).FirstOrDefault();
            var gatewayData = JsonSerializer.Deserialize<PaymentGatewayDetails>(data.PaymentGatewayDetails);
            string gatewayUrl = $"{gatewayData.Url}/transaction_token";

            var requestData = new Dictionary<string, string>
            {
                { "ssl_merchant_id", gatewayData.MerchantId },
                { "ssl_user_id", gatewayData.UserId },
                { "ssl_pin", gatewayData.Pin },
                { "ssl_vendor_id", gatewayData.VendorId },
                { "ssl_amount", tokenRequest.Amount },
                { "ssl_transaction_type", tokenRequest.PaymentMode },
                { "ssl_invoice_number", tokenRequest.InvoiceNumber }
            };

            var response = await _httpClient.PostAsync(gatewayUrl, new FormUrlEncodedContent(requestData));
            return response;
        }
    }
}
