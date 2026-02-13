using Naava.Application.DTO.Auditable;
using Naava.Core.Enums;

namespace Naava.Application.DTO.PreOpbyInsuranceandCareplan
{
    public record PreOpbyInsuranceandCareplanResponse : AuditableResponse
    {
        public int? VOBId { get; set; }
        public int? CarePlanId { get; set; }
        public MandatedBy MandatedBy { get; set; }
        public Guid UserId { get; set; }
        public bool isCompleted { get; set; }
        public DateTime CompletedDate { get; set; }
        public DateTime DueDate { get; set; }
        public string? UploadDocuments { get; set; }
        public string? PreOPActivitiesName { get; set; }
    }
}
