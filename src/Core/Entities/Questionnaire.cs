using Naava.Core.Enums;
using System.ComponentModel;

namespace Naava.Core.Entities
{
    public record Questionnaire
    {
        public string Question { get; set; }
        public AnswerTypeEnum AnswerType { get; set; }
        [DefaultValue(null)]
        public List<Questionnaire>? LinkedQuestions { get; set; }
        public List<Answers> UserAnswer { get; set; }
        public List<Answers> PossibleAnswers { get; set; }
        public bool isBoost { get; set; }
        public List<string> BoostAnswers { get; set; }
        public CalculateFunctionEnum Function { get; set; }
    }

    //public record ServiceLineQuestion : Questionnaire
    //{
    //    public bool isBoost { get; set; }
    //    public List<string> BoostAnswers { get; set; }
    //}
    public record Answers
    {
        public string Info { get; set; }
        public string? Key { get; set; }
        public string? Value { get; set; }


    }
}
