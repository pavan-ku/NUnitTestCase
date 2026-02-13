using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.NaavaTaskVideo;
using Naava.Application.DTO.TaskForRole;
using System.ComponentModel;

namespace Naava.Application.DTO.NaavaTask
{
    public record NaavaTaskResponse : AuditableResponse
    {
        public string name { get; set; }
        public string description { get; set; }
        public DateTime startDate { get; set; }
        public DateTime endDate { get; set; }
        public virtual ICollection<NaavaTaskVideoResponse> NaavaTaskVideo { get; set; }
        public virtual ICollection<TaskForRoleResponse> TaskForRole { get; set; }
        //public List<VideoList> video { get; set; }
        public string resources { get; set; }
        public DateTime DueDate { get; set; }
        [DefaultValue(false)]
        public bool isCompleted { get; set; }
    }
}
