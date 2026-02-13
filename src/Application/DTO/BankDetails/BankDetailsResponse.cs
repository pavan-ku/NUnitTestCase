using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.BankDetails
{
    public record BankDetailsResponse : AuditableResponse
    {
        public string BankName { get; set; }
        public string AccountNo { get; set; }
        public string RoutingNo { get; set; }
        public string PercentageOfPay { get; set; }
        public string AccountType { get; set; }
        public Guid UserId { get; set; }
    }
}
