using Naava.Application.DTO.Auditable;
using Naava.Core.Entities;

namespace Naava.Application.DTO.PredefinedQuestionnaire
{
    public record PredefinedQuestionnaireResponse : AuditableResponse
    {
        public List<Questionnaire> Questionnaire { get; set; }
    }
}
