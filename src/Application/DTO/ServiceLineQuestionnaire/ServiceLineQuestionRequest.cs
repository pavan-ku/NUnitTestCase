using Naava.Application.DTO.Auditable;
using Naava.Core.Entities;

namespace Naava.Application.DTO.ServiceLineQuestionnaire
{
    public record ServiceLineQuestionRequest : AuditableRequest
    {
        public string EmailId { get; set; }
        public List<Questionnaire> Questionnaire { get; set; }
    }
}
