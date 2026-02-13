using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.Vendors;

namespace Naava.Application.DTO.VendorPerformance
{
    public record VendorPerformanceResponse : AuditableResponse
    {
        public string SelectYear { get; set; }
        public double Rating { get; set; }
        public string Comments { get; set; }
        public int VendorsId { get; set; }
        public VendorsResponse vendors { get; set; }



    }
}
