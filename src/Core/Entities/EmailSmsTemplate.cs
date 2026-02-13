using Naava.Core.Entities.BaseEntity;
namespace Naava.Core.Entities
{
    public class EmailSmsTemplate : AuditableEntity
    {
        public TemplateEnum TypeTemplate { get; set; }
        public string Name { get; set; }
        public string Subject { get; set; }
        public string Description { get; set; }
        public string VersionNumber { get; set; }
        public DateTime EffectiveStartDate { get; set; }
        public DateTime EffectiveEndDate { get; set; }
        public string TemplateDetails { get; set; }

    }
    public enum TemplateEnum
    {
        Email = 1,
        Sms = 2
    }
}
