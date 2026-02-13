using Naava.Application.DTO.Auditable;


namespace Naava.Application.DTO.MakePayment
{
    public record MakePaymentRequest : AuditableRequest
    {
        public string Amount { get; set; }
        public string Description { get; set; }
        public DateTime DueDate { get; set; }
        public string Status { get; set; }
    }
}
