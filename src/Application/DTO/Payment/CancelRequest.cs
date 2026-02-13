using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.Payment
{
    public record CancelRequest : IAuditableRequest
    {
        public string? ssl_txn_auth_token { get; set; }
        public string? ssl_vendor_id { get; set; }
        public string? ssl_transaction_type { get; set; }
        public string? ssl_invoice_number { get; set; }
        public string? ssl_amount { get; set; }
    }
}
