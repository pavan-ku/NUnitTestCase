using Naava.Core.Entities.BaseEntity;

namespace Naava.Core.Entities
{
    public class Survey : AuditableEntity
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string ShortName { get; set; }
        public string Link { get; set; }
        public string TriggerAfter { get; set; }
        public virtual ICollection<SurveyQuestions> SurveyQuestions { get; set; }
        public virtual ICollection<SendPostCareSurvey> SendPostCareSurveys { get; set; }

    }
}
