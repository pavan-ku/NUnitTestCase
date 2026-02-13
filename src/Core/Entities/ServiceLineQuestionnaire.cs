using Naava.Core.Entities.BaseEntity;

namespace Naava.Core.Entities
{
    public class ServiceLineQuestionnaire : AuditableEntity
    {
        public Guid UserId { get; set; }
        public string Questionnaire { get; set; }
    }
}
