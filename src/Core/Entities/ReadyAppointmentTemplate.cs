using Naava.Core.Entities.BaseEntity;

namespace Naava.Core.Entities
{
    public class ReadyAppointmentTemplate : AuditableEntity
    {
        public string Version { get; set; }
        public string Label { get; set; }
        public string? Shortname { get; set; }
        public int SequenceNumber { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string TemplateDetails { get; set; }
    }
}
