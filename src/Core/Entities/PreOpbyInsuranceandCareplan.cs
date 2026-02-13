using Naava.Core.Entities.BaseEntity;
using Naava.Core.Enums;
using System.ComponentModel.DataAnnotations;

namespace Naava.Core.Entities
{
    public class PreOpbyInsuranceandCareplan : AuditableEntity
    {
        public int? VOBId { get; set; }
        public VOB VOB { get; set; }
        public int? CarePlanId { get; set; }
        public CarePlan CarePlan { get; set; }
        public MandatedBy MandatedBy { get; set; }
        public Guid UserId { get; set; }
        public bool isCompleted { get; set; }
        public DateTime CompletedDate { get; set; }
        public DateTime DueDate { get; set; }
        public string? UploadDocuments { get; set; }
        [StringLength(1000)]
        public string? PreOPActivitiesName { get; set; }

        public virtual ICollection<PreOpCompleted> PreOpCompleted { get; set; }
    }


}
