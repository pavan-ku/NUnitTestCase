using Naava.Core.Entities.BaseEntity;
using System.ComponentModel.DataAnnotations;

namespace Naava.Core.Entities
{
    public class SendPostCareSurvey : AuditableEntity
    {
        public Guid UserId { get; set; }
        public int SurveyId { get; set; }
        public Survey Survey { get; set; }
        public string Questionnaire { get; set; }
        [StringLength(500)]
        public string? Comments { get; set; }
    }

}
