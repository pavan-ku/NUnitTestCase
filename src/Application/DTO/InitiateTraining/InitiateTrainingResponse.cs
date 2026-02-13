using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EmployeeDetail;
using Naava.Application.DTO.NaavaTask;

namespace Naava.Application.DTO.InitiateTraining
{
    public record InitiateTrainingResponse : AuditableResponse
    {
        public string employeeId { get; set; }
        public int TaskId { get; set; }
        public virtual NaavaTaskResponse NaavaTask { get; set; }
        public string status { get; set; }
        public bool IsInitiated { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime CompletedDate { get; set; }
        public EmployeeDetailResponse employeedetails { get; set; }
    }
}
