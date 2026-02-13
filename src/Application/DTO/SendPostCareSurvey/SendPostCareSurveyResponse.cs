using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.User;
using Naava.Core.Entities;

namespace Naava.Application.DTO.SendPostCareSurvey
{
    public record SendPostCareSurveyResponse : AuditableResponse
    {
        public Guid UserId { get; set; }
        public int SurveyId { get; set; }
        public List<Questionnaire> Questionnaire { get; set; }
        public UserResponse User { get; set; }
        public string Comments { get; set; }

    }
}
