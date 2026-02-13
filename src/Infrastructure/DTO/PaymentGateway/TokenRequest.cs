

namespace Naava.Infrastructure.DTO.PaymentGateway
{
    public class TokenRequest
    {
        public string InvoiceNumber { get; set; }
        public string Amount { get; set; }
        public string PaymentMode { get; set; }

    }
}
