using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.ReadyAppointmentTemplate
{
    public record ReadyAppointmentTemplateResponse : AuditableResponse
    {
        public string Version { get; set; }
        public string Label { get; set; }
        public string Shortname { get; set; }
        public int SequenceNumber { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public ReadyAppointmentTemplateInfo TemplateDetails { get; set; }
    }
}
