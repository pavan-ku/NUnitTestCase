using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.CarePlan
{
    public record CarePlanRequest : AuditableRequest
    {
        public Guid UserId { get; set; }
        public string InvestigationDetails { get; set; }
        public int FacilityId { get; set; }
        public List<Care> CareDetails { get; set; }
        public List<PreOp> PreOpRequirements { get; set; }
    }

    public record Care
    {
        public int? Id { get; set; }
        public string NameOfProcedure { get; set; }
        public string CPTCodes { get; set; }
        public string ICD10Codes { get; set; }
        public string? AnasthesiaType { get; set; }
        public string? AdmitStatus { get; set; }
        public string? Description { get; set; }

    }

    public record PreOp
    {
        public int? Id { get; set; }
        public string NameOfTest { get; set; }
        public bool isCompleted { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public DateTime ActivityDueDate { get; set; }
    }
}
