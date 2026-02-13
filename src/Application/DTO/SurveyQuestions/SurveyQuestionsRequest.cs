using Naava.Application.DTO.Auditable;
using Naava.Core.Entities;

namespace Naava.Application.DTO.SurveyQuestions
{
    public record SurveyQuestionsRequest : AuditableRequest
    {
        public string Question { get; set; }
        public int SurveyId { get; set; }
        public Questiontype QuestionType { get; set; }
        public string[]? Options { get; set; }

    }
}
