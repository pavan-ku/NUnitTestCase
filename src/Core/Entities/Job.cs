using Naava.Core.Entities.BaseEntity;

namespace Naava.Core.Entities
{
    public class Job : AuditableEntity
    {
        public string JobDescription { get; set; }
        public string SocialMedias { get; set; }
        public int NumberOfPositions { get; set; }
        public int NumberOfApplicants { get; set; }
        public virtual ICollection<HiringInitiatives> HiringInitiatives { get; set; }
        public virtual ICollection<BackgroundCheck> BackgroundCheck { get; set; }
        public virtual ICollection<UploadOfferLetter> UploadOfferLetter { get; set; }
        public virtual ICollection<ReferenceCheck> ReferenceChecks { get; set; }
    }
}
