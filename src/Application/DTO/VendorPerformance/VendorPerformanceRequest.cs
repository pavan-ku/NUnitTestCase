using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.VendorPerformance
{
    public record VendorPerformanceRequest : AuditableRequest
    {
        public string SelectYear { get; set; }
        public double Rating { get; set; }
        public string Comments { get; set; }
        public int VendorsId { get; set; }

    }
}
