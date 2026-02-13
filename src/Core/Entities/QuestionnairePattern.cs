using Naava.Core.Entities.BaseEntity;
using Naava.Core.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace Naava.Core.Entities
{
    public class QuestionnairePattern : AuditableEntity
    {
        public string Questionnaire { get; set; }
        public int ModulesId { get; set; }
        public QuestionnaireTypeEnum Type { get; set; }

        private List<Questionnaire> _questionnaire;
        [NotMapped]
        public List<Questionnaire> Questions
        {
            get
            {
                return _questionnaire = System.Text.Json.JsonSerializer.Deserialize<List<Questionnaire>>(Questionnaire);
            }
            set
            {
                _questionnaire = value;
                Questionnaire = System.Text.Json.JsonSerializer.Serialize(_questionnaire);
            }
        }
    }
}
