using Naava.Application.DTO.Auditable;
using Naava.Core.Entities;
using Naava.Core.Enums;

namespace Naava.Application.DTO.QuestionnairePattern
{
    public record QuestionnairePatternRequest : AuditableRequest
    {
        public List<Questionnaire> Questionnaire { get; set; }
        public int ModulesId { get; set; }
        public QuestionnaireTypeEnum Type { get; set; }
    }




}
