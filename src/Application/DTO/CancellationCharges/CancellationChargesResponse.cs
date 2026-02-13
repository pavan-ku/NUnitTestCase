using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.CancellationCharges
{
    public record CancellationChargesResponse : AuditableResponse
    {
        public string typeOfCharge { get; set; }
        public decimal sevenDaysBefore { get; set; }
        public decimal fifteenDaysBefore { get; set; }
        public decimal thirtyDaysBefore { get; set; }
    }
}
