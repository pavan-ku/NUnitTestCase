using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.BackgroundCheck
{
    public record BackgroundCheckResponse : AuditableResponse
    {
        public int jobId { get; set; }
        public string? firstName { get; set; }
        public string? middeleName { get; set; }
        public string? lastName { get; set; }
        public DateTime date { get; set; }
        public string? document { get; set; }
    }
}
