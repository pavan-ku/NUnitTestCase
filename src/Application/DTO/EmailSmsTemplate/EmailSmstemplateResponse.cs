using Naava.Application.DTO.Auditable;
using Naava.Core.Entities;

namespace Naava.Application.DTO.EmailSmsTemplate
{
    public record EmailSmstemplateResponse : AuditableResponse
    {
        public TemplateEnum TypeTemplate { get; set; }
        public string name { get; set; }
        public string subject { get; set; }
        public string description { get; set; }
        public string versionNumber { get; set; }
        public DateTime effectiveStartDate { get; set; }
        public DateTime effectiveEndDate { get; set; }
        public EmailTemplateInfo templateDetails { get; set; }
    }
}
