using Naava.Core.Entities.BaseEntity;
using System.ComponentModel.DataAnnotations.Schema;

namespace Naava.Core.Entities
{
    public class UserPipeline : AuditableEntity
    {
        public Guid UserId { get; set; }
        public int PipelineId { get; set; }
        public virtual Pipeline Pipeline { get; set; }
        public string StageStatuses { get; set; }// {{stageId:1, Status: 1},{stageId:2, Status: 1},{stageId:3, Status: 1}

        private List<StageStatus> _stageStatuses;

        [NotMapped]
        public List<StageStatus> Stages
        {
            get
            {
                return _stageStatuses = System.Text.Json.JsonSerializer.Deserialize<List<StageStatus>>(StageStatuses);
            }
            set
            {
                _stageStatuses = value;
                StageStatuses = System.Text.Json.JsonSerializer.Serialize(_stageStatuses);
            }
        }
    }
}
