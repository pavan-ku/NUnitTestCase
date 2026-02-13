using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.ScheduleSurgery
{
    public record ScheduleSurgeryResponse : AuditableResponse
    {
        public Guid PatientId { get; set; }
        public Guid ExpertId { get; set; }
        public int PracticeId { get; set; }
        public string EmailId { get; set; }
        public DateTime Date { get; set; }
        public TimeOnly Time { get; set; }
        public TimeOnly LengthOfProcedure { get; set; }
        public int CarePlanId { get; set; }
        public int AppointmentSlotsId { get; set; }

    }
}
