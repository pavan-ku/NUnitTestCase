using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.EmployeeDetail
{
    public record EmployeeOnboardingRequest : IAuditableRequest
    {
        public string? EmployeeID { get; set; }
        public string? Status { get; set; }
        public string? Comments { get; set; }

    }
}
