using Naava.Application.DTO.Auditable;
using Naava.Core.Entities;

namespace Naava.Application.DTO.SendPostCareSurvey
{
    public record SendPostCareSurveyRequest : AuditableRequest
    {
        public Guid UserId { get; set; }
        public int SurveyId { get; set; }
        public List<Questionnaire> Questionnaire { get; set; }
        public string Comments { get; set; }

    }
}
