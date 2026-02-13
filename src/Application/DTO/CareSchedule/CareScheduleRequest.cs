using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.CareSchedule
{
    public record CareScheduleRequest : AuditableRequest
    {
        public string medicalProcedure { get; set; }
        public DateTime date { get; set; }
        public Guid userId { get; set; }
        public int carePlanId { get; set; }
    }
}
