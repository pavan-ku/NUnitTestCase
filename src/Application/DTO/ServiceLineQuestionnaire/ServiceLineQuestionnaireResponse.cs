using Naava.Application.DTO.Auditable;
using Naava.Core.Entities;

namespace Naava.Application.DTO.ServiceLineQuestionnaire
{
    public record ServiceLineQuestionnaireResponse : AuditableResponse
    {
        public Guid UserId { get; set; }
        public List<Questionnaire> Questionnaire { get; set; }
    }
}
