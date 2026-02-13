using Naava.Core.Entities.BaseEntity;


namespace Naava.Core.Entities
{
    public class SocialMediaTemplate : AuditableEntity
    {
        public SocialTemplateEnum TypeofTemplate { get; set; }
        public string? ShortName { get; set; }
        public string? Description { get; set; }
        public string TemplateDetails { get; set; }
    }
    public enum SocialTemplateEnum
    {
        Youtube = 1,
        Facebook = 2,
        Instagram = 3,
        TikTok = 4
    }
}
