using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.ReadyAppointmentTemplate
{
    public record ReadyAppointmentTemplateRequest : AuditableRequest
    {
        public string Version { get; set; }
        public string Label { get; set; }
        public string Shortname { get; set; }
        public int SequenceNumber { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public ReadyAppointmentTemplateInfo TemplateDetails { get; set; }
    }
    public record ReadyAppointmentTemplateInfo
    {
        public string Template { get; set; }
        public List<KeyValuePair<string, string>> MappedValues { get; set; }
    }
}
