using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.Payment
{
    public record SuccessRequest : IAuditableRequest
    {
        public string? ssl_amount { get; set; }
        public string? ssl_card_short_description { get; set; }
        public string? ssl_avs_address { get; set; }
        public string? ssl_state { get; set; }
        public string? ssl_last_name { get; set; }
        public string? ssl_approval_code { get; set; }
        public string? ssl_email { get; set; }
        public string? ssl_avs_zip { get; set; }
        public string? ssl_exp_date { get; set; }
        public string? ssl_address2 { get; set; }
        public string? ssl_country { get; set; }
        public string? ssl_city { get; set; }
        public string? ssl_first_name { get; set; }
        public string? ssl_invoice_number { get; set; }
        public string? ssl_txn_id { get; set; }
        public string? ssl_transaction_type { get; set; }
        public string? ssl_result { get; set; }
        public string? ssl_result_message { get; set; }
        public string? ssl_card_number { get; set; }
        public string? ssl_avs_response { get; set; }
        public string? ssl_cvv2_response { get; set; }
        public string? ssl_txn_time { get; set; }
    }
}
