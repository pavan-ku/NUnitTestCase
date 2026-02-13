using Naava.Infrastructure.DTO.PaymentGateway;

namespace Naava.Infrastructure.Interfaces
{
    public interface IPaymentGatewayService
    {
        Task<HttpResponseMessage> GetSessionToken(TokenRequest tokenRequest);
    }
}
