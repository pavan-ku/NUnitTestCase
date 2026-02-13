using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.InitiateTraining
{
    public record InitiateTrainingRequest : AuditableRequest
    {
        public string employeeId { get; set; }
        public int TaskId { get; set; }
        public string status { get; set; }
        public bool IsInitiated { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime CompletedDate { get; set; }

    }
}
