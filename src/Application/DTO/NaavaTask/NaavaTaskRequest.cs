using Naava.Application.DTO.Auditable;
using Naava.Core.Entities;
using System.ComponentModel;

namespace Naava.Application.DTO.NaavaTask
{
    public record NaavaTaskRequest : AuditableRequest
    {
        public string name { get; set; }
        public string description { get; set; }
        public DateTime startDate { get; set; }
        public DateTime endDate { get; set; }
        public Guid[] RoleId { get; set; }
        // public List<TaskForRoleRequest> TaskForRoles { get; set; }
        public int[] VideoId { get; set; }
        public List<FileRequestDto> resources { get; set; }
        public DateTime DueDate { get; set; }
        [DefaultValue(false)]
        public bool isCompleted { get; set; }
    }

}
