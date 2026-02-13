using Naava.Core.Entities.BaseEntity;


namespace Naava.Core.Entities
{
    public class SurveyAnswer : AuditableEntity
    {
        public Guid UserId { get; set; }
        public int QuestionId { get; set; }
        public virtual SurveyQuestions SurveyQuestions { get; set; }
        public string Answer { get; set; }
        //public YesOrNoQuestionsAnswer? YesOrNoQuestionsAnswer { get; set; }
        //public MultipleChoiceAnswer? MultipleChoiceAnswer { get; set; }
        //public RatingScaleAnswer? RatingScaleAnswer { get; set; }   
        //public StarRateAnswer? StarRateAnswer { get; set; }


    }
    public enum AnswerType
    {
        //public enum YesOrNoQuestionsAnswer
        //{
        //    Yes = 1,
        //    No = 2
        //}
        //public enum MultipleChoiceAnswer
        //{
        //    Good = 1,
        //    VeryGood = 1,
        //    Average = 2,
        //    Bad = 3,
        //    veryBad = 4
        //}
        //public enum RatingScaleAnswer
        //{
        //    One = 1,
        //    Two = 1,
        //    Three = 2,
        //    Four = 3,
        //    Five = 4,
        //}
        //public enum StarRateAnswer
        //{
        //    OneStar = 0,
        //    TwoStar = 1,
        //    ThreeStar = 2,
        //    FourStar = 3,
        //    FiveStar = 4,

        //}

    }


}
