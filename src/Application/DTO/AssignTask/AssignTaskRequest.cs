using Naava.Application.DTO.Auditable;
using Naava.Core.Entities;

namespace Naava.Application.DTO.AssignTask
{
    public record AssignNaavaTaskRequest : AuditableRequest
    {
        public Guid AssignTo { get; set; }
        public string Priority { get; set; }
        public DateTime DueDate { get; set; }
        public string TaskName { get; set; }
        public string? TaskDescription { get; set; }
        public UserType UserType { get; set; }
        public string Status { get; set; }
        public string? Remarks { get; set; }
        public FileRequestDto? UploadDocument { get; set; }
    }
}
