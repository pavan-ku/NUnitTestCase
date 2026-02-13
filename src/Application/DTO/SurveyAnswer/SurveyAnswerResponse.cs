using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.Survey;
using Naava.Application.DTO.SurveyQuestions;
using Naava.Application.DTO.User;

namespace Naava.Application.DTO.SurveyAnswer

{
    public record SurveyAnswerResponse : AuditableResponse
    {
        public Guid UserId { get; set; }
        public UserResponse? User { get; set; }
        public int QuestionId { get; set; }
        public virtual SurveyQuestionsResponse SurveyQuestions { get; set; }
        public string Answer { get; set; }

        public SurveyResponse Survey { get; set; }
    }
}
