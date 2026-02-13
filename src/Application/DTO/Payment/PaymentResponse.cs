using Naava.Application.DTO.Auditable;
using Naava.Core.Enums;

namespace Naava.Application.DTO.Payment
{
    public record PaymentResponse : AuditableResponse
    {
        public PaymentStatusEnum PaymentStatus { get; set; }
        public PaymentModeEnum PaymentMode { get; set; }
        public double Amount { get; set; }
        public PaymentInfo? PaymentDetailInfo { get; set; }
        public bool? IsPartial { get; set; }
        public string? TransactionId { get; set; }

    }


    public record PaymentInfo
    {
        public CancelledInfo? CancelledInfo { get; set; }
        public DeclinedInfo? DeclinedInfo { get; set; }
        public SuccessfulInfo? SuccessfulInfo { get; set; }
        public OfflineTransactionInfo? OfflineTransactionInfo { get; set; }
    }

    public record CancelledInfo
    {
        public string? ssl_txn_auth_token { get; set; }
        public string? ssl_vendor_id { get; set; }
        public string? ssl_transaction_type { get; set; }
        public string ssl_invoice_number { get; set; }
        public string ssl_amount { get; set; }
    }

    public record DeclinedInfo
    {
        public string ssl_amount { get; set; }
        public string? ssl_card_short_description { get; set; }
        public string? ssl_avs_address { get; set; }
        public string? ssl_state { get; set; }
        public string? ssl_last_name { get; set; }
        public string? ssl_email { get; set; }
        public string? ssl_avs_zip { get; set; }
        public string? ssl_exp_date { get; set; }
        public string? ssl_address2 { get; set; }
        public string? ssl_country { get; set; }
        public string? ssl_city { get; set; }
        public string? ssl_first_name { get; set; }
        public string ssl_invoice_number { get; set; }
        public string? ssl_txn_id { get; set; }
        public string? ssl_transaction_type { get; set; }
        public string? ssl_result { get; set; }
        public string? ssl_result_message { get; set; }
        public string? ssl_card_number { get; set; }
        public string ssl_txn_time { get; set; }
    }

    public record SuccessfulInfo
    {
        public string ssl_amount { get; set; }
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
        public string ssl_invoice_number { get; set; }
        public string? ssl_txn_id { get; set; }
        public string? ssl_transaction_type { get; set; }
        public string? ssl_result { get; set; }
        public string? ssl_result_message { get; set; }
        public string? ssl_card_number { get; set; }
        public string? ssl_avs_response { get; set; }
        public string? ssl_cvv2_response { get; set; }
        public string? ssl_txn_time { get; set; }
    }

    public record OfflineTransactionInfo
    {
        public string? TransactionId { get; set; }
        public string? MoreInfo { get; set; }
    }
}
