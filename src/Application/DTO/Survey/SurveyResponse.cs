using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.Survey
{
    public record SurveyResponse : AuditableResponse
    {
        public string Name { get; set; }
        public string ShortName { get; set; }
        public string Description { get; set; }
        public string Link { get; set; }
        public string TriggerAfter { get; set; }
    }
}
