using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.Survey;
using Naava.Core.Entities;

namespace Naava.Application.DTO.SurveyQuestions
{
    public record SurveyQuestionsResponse : AuditableResponse
    {
        public string Question { get; set; }
        public int SurveyId { get; set; }
        public Questiontype QuestionType { get; set; }
        public string[]? Options { get; set; }
        public SurveyResponse Survey { get; set; }
    }
}
