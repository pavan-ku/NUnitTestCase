using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.SurveyAnswer
{
    public record SurveyAnswerRequest : AuditableRequest
    {
        public Guid UserId { get; set; }
        public int QuestionId { get; set; }
        public string Answer { get; set; }
    }

}
