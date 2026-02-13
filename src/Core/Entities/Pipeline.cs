using Naava.Core.Entities.BaseEntity;
using Naava.Core.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace Naava.Core.Entities
{
    public class Pipeline : AuditableEntity
    {
        public string PipelineTitle { get; set; }
        public string AssociatedStages { get; set; }
        public virtual ICollection<UserPipeline> UserPipelines { get; set; }

        private List<StageStatus> _stageStatuses;

        [NotMapped]
        public List<StageStatus> Stages
        {
            get { return _stageStatuses = System.Text.Json.JsonSerializer.Deserialize<List<StageStatus>>(AssociatedStages); }

            set
            {
                _stageStatuses = value;
                AssociatedStages = System.Text.Json.JsonSerializer.Serialize(_stageStatuses);
            }
        }
    }
    public record StageStatus
    {
        public DateTime CreatedDate { get; set; }
        public int StageId { get; set; }
        public StageStatusEnum Status { get; set; }
        public DateTime updatedDate = DateTime.UtcNow;
    }
}
