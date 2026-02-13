using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.ForecastCharges
{
    public record ForecastChargesResponse : AuditableResponse
    {
        public string details { get; set; }
        public double? insurance { get; set; }
        public double? selfPay { get; set; }
        public double? finance { get; set; }
        public Guid userId { get; set; }
        public int carePlanId { get; set; }
    }
}
