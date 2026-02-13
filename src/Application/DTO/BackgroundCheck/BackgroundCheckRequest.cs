using Naava.Application.DTO.Auditable;
using Naava.Core.Entities;

namespace Naava.Application.DTO.BackgroundCheck
{
    public record BackgroundCheckRequest : AuditableRequest
    {
        public int jobId { get; set; }
        public string firstName { get; set; }
        public string? middeleName { get; set; }
        public string lastName { get; set; }
        public DateTime date { get; set; }
        public FileRequestDto? document { get; set; }
    }
}
