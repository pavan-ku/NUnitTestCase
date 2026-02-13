using Naava.Core.Entities.BaseEntity;

namespace Naava.Core.Entities
{
    public class PreOpCompleted : AuditableEntity
    {
        public bool IsCompleted { get; set; }
        public int PreOpbyInsuranceandCareplanId { get; set; }
        public PreOpbyInsuranceandCareplan PreOpbyInsuranceandCareplan { get; set; }
        public string UploadDocument { get; set; }
    }
}
