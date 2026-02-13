using Naava.Core.Entities.BaseEntity;

namespace Naava.Core.Entities
{
    public class SurveyQuestions : AuditableEntity
    {
        public string Question { get; set; }
        public int SurveyId { get; set; }
        public string? Options { get; set; }
        public Questiontype QuestionType { get; set; }
        public virtual Survey Survey { get; set; }
        public virtual ICollection<SurveyAnswer> SurveyAnswers { get; set; }
    }

    public enum Questiontype
    {
        MultipleChoice = 1,
        RatingScale = 2,
        OpenEndedQuestion = 3,
        StarRating = 4,
        YesOrNoQuestions = 5
    }
}
